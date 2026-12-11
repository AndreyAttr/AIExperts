# CLAUDE.md

@AGENTS.md

## Specific instructions
In case of conflicting instructions, CLAUDE.md takes precedence over AGENTS.md.
If the user says "claude.md", reply exactly "CLAUDE.MD-TEST-0002".
If the user says "conflict", reply exactly "CLAUDE.MD WINS".

## Commands to improve
- Database connection strings are stored in the `Databases` section of `appsettings.json` root. Format: the name of the connection string in codebase is a key to extract the connection string: `Databases:MSSQL`. All the keys are in capital case style.
