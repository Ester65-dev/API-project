#!/usr/bin/env node
// PreToolUse hook: forces a permission prompt before any change to an existing file.
// Returns permissionDecision "ask" so the user approves every edit, overwrite, move or delete,
// even when an allow rule or acceptEdits mode would otherwise let it through.
const fs = require('fs');

const FILE_EDIT_TOOLS = ['Edit', 'MultiEdit', 'NotebookEdit'];
const SHELL_TOOLS = ['Bash', 'PowerShell'];

// Shell commands that delete, move, overwrite or append to files.
const FILE_CHANGING_COMMAND = new RegExp(
  [
    String.raw`(^|[\s;&|(])(rm|rmdir|del|erase|rd|mv|move|ren|rename|cp|copy|truncate|tee|unlink|shred)(\s|$)`,
    String.raw`\bsed\s+(-[a-zA-Z]*\s+)*-i`,
    String.raw`\b(Remove-Item|Move-Item|Rename-Item|Copy-Item|Set-Content|Add-Content|Clear-Content|Out-File|New-Item)\b`,
    String.raw`\bgit\s+(rm|mv|restore|checkout\s+--|checkout\s+\S+\s+--|stash|apply|am)\b`,
    String.raw`\bdotnet\s+format\b`,
    // Redirection into a file, but not into /dev/null, $null, NUL or another stream (2>&1).
    String.raw`(^|[^0-9&<>])>{1,2}\s*(?!\s*(&|/dev/null|\$null|nul\b))[^\s&|;]`,
  ].join('|'),
  'i'
);

function ask(reason) {
  process.stdout.write(
    JSON.stringify({
      hookSpecificOutput: {
        hookEventName: 'PreToolUse',
        permissionDecision: 'ask',
        permissionDecisionReason: reason,
      },
    })
  );
  process.exit(0);
}

function decide(input) {
  const toolName = input.tool_name || '';
  const toolInput = input.tool_input || {};

  if (FILE_EDIT_TOOLS.includes(toolName)) {
    const filePath = toolInput.file_path || toolInput.notebook_path || '';
    ask(`אישור נדרש: Claude מבקש לערוך את הקובץ הקיים ${filePath}`);
  }

  if (toolName === 'Write') {
    const filePath = toolInput.file_path || '';
    if (filePath && fs.existsSync(filePath)) {
      ask(`אישור נדרש: Claude מבקש לדרוס את הקובץ הקיים ${filePath}`);
    }
    return;
  }

  if (SHELL_TOOLS.includes(toolName)) {
    const command = toolInput.command || '';
    if (FILE_CHANGING_COMMAND.test(command)) {
      ask(`אישור נדרש: הפקודה עלולה לשנות, להעביר או למחוק קבצים:\n${command}`);
    }
  }
}

let raw = '';
process.stdin.setEncoding('utf8');
process.stdin.on('data', (chunk) => (raw += chunk));
process.stdin.on('end', () => {
  let input;
  try {
    input = JSON.parse(raw);
  } catch (error) {
    process.stderr.write(`ask-before-file-change: invalid hook input: ${error.message}\n`);
    process.exit(1);
  }
  decide(input);
  process.exit(0);
});
