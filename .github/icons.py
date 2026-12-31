"""Package high-resolution action art from XIVAPI v2."""
import json
import struct
import subprocess
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

API = "https://v2.xivapi.com/api"
OUTPUT = Path("RaidRecast/bin/Release/net10.0/icons")
# Track the initial cast while displaying Technical Finish and Tempera Grassa.
DISPLAY = {15998: 16004, 34685: 34686}


def fetch(endpoint):
    return subprocess.check_output([
        "curl", "-fsS", "--max-time", "30", "--retry", "3",
        "--user-agent", "RaidRecast (github.com/lucidfsn/RaidRecast)",
        f"{API}/{endpoint}",
    ])


def download(item):
    icon, path = item
    data = fetch(f"asset?path={path}&format=png")
    if (data[:8] != b"\x89PNG\r\n\x1a\n" or data[12:16] != b"IHDR"
            or data[16:24] != struct.pack(">II", 80, 80)
            or not data.endswith(b"IEND\xaeB`\x82")):
        raise ValueError(f"Invalid icon {icon}")
    (OUTPUT / f"{icon}.png").write_bytes(data)


def main():
    actions = json.loads(Path("RaidRecast/Actions.json").read_text(encoding="utf-8"))
    expected = {DISPLAY.get(a["Id"], a["Id"]): a["Icon"] for a in actions}
    rows = ",".join(map(str, sorted(expected)))
    response = json.loads(fetch(f"sheet/Action?rows={rows}&fields=Name,Icon&limit=100"))
    icons = {}
    for row in response["rows"]:
        action = row["row_id"]
        icon = row["fields"]["Icon"]
        number = expected.pop(action)
        path = f"ui/icon/{number // 1000 * 1000:06}/{number:06}_hr1.tex"
        if icon["id"] != number or icon["path_hr1"] != path:
            raise ValueError(f"Unexpected icon for action {action}: {icon}")
        icons[number] = path
    if expected:
        raise ValueError(f"Missing actions: {list(expected)}")
    OUTPUT.mkdir(parents=True, exist_ok=True)
    with ThreadPoolExecutor(max_workers=3) as pool:
        list(pool.map(download, icons.items()))
    print(f"Verified {len(actions)} rules and packaged {len(icons)} XIVAPI icons.")


if __name__ == "__main__":
    main()
