# MCP Setup

## Blender MCP

Package: `mcp-for-blender` from `ahujasid/mcp-for-blender`.

```powershell
winget install --id=astral-sh.uv -e
uvx mcp-for-blender setup
```

In Blender:
1. `Edit > Preferences > Add-ons`.
2. Enable `Interface: MCP for Blender`.
3. Press `N` in the 3D viewport.
4. Open `MCP for Blender`.
5. `Start MCP Server`.

OpenCode config entry:

```json
{
  "mcp": {
    "servers": {
      "blender": {
        "type": "local",
        "command": ["uvx", "mcp-for-blender"],
        "enabled": true,
        "environment": {
          "BLENDER_HOST": "localhost",
          "BLENDER_PORT": "9876"
        }
      }
    }
  }
}
```

## Unity MCP

Package Manager git URL:

```
https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#v10.0.0
```

Then `Window > MCP for Unity > Configure All Detected Clients`.

Requirements: Unity 2021.3-6.x, Python 3.10+, uv.

## Use

- Blender: blockout, model, UV, palette, render check, FBX export.
- Unity: import, prefab, materials, scene, tests, console, build.
- Browse: mechanics research, license checks, docs.

## Guardrails

- Commit before a batch of agent edits.
- One asset or one system per MCP task.
- Compile and run tests after each batch.
- Save `.blend` before code execution.
- Keep Blender MCP on localhost.
- Log every asset license in `ASSETS.md`.
