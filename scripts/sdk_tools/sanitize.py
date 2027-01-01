"""Publish declarations without embedded field initializer values."""
import re
from .parser import OFFSET


def declaration_without_initializer(signature, offset):
    declaration = signature.rsplit('//Field offset:', 1)[0].strip()
    declaration = declaration.split(' = ', 1)[0].strip().rstrip(';') + ';'
    return f'{declaration} //Field offset: 0x{offset:X}'


def sanitize_source(source):
    lines = []
    awaiting_rva_body = False
    skipping_rva_body = False
    rva_brace_depth = 0

    for line in source.splitlines(keepends=True):
        newline = '\\n' if line.endswith('\\n') else ''
        code = line.split('//', 1)[0]

        # Cpp2IL emits RVA-backed static arrays as a field declaration followed
        # by a brace-delimited byte payload. Keep the declaration but never
        # publish the payload. Preserve blank lines to retain source line numbers.
        if skipping_rva_body:
            rva_brace_depth += code.count('{') - code.count('}')
            lines.append(newline)
            if rva_brace_depth <= 0:
                skipping_rva_body = False
                rva_brace_depth = 0
            continue

        if awaiting_rva_body:
            if not code.strip():
                lines.append(newline)
                continue
            if code.lstrip().startswith('{'):
                rva_brace_depth = code.count('{') - code.count('}')
                lines.append(newline)
                awaiting_rva_body = False
                skipping_rva_body = rva_brace_depth > 0
                continue
            # If this Cpp2IL version did not emit a separate initializer block,
            # resume normal processing rather than swallowing the next member.
            awaiting_rva_body = False

        match = OFFSET.search(line.rstrip('\\r\\n'))
        if match:
            has_rva = 'Has Field RVA' in line
            indent = re.match(r'\\s*', line)[0]
            line = indent + declaration_without_initializer(
                line.strip(), int(match[1], 16)
            ) + newline

            if has_rva:
                # Normally the opening brace is on the next line. Also handle
                # an opening brace emitted on the declaration line itself.
                initializer_code = code
                rva_brace_depth = (
                    initializer_code.count('{') - initializer_code.count('}')
                )
                if rva_brace_depth > 0:
                    skipping_rva_body = True
                else:
                    awaiting_rva_body = True

        if not line.strip():
            line = newline
        lines.append(line)

    return ''.join(lines).rstrip() + '\\n'
