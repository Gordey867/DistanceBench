import json
from http.server import BaseHTTPRequestHandler, HTTPServer
from pathlib import Path
from time import time
from uuid import UUID

CONFIG = {"sensor": "DT-3", "distances": [50, 100, 150], "tolerance": 2}
RESULTS = Path(__file__).with_name("sessions")

class CalibrationAPI(BaseHTTPRequestHandler):
    def reply(self, status, data):
        body = json.dumps(data, ensure_ascii=False).encode()
        self.send_response(status)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        if self.path != "/sensor-config":
            return self.reply(404, {"error": "Unknown route"})
        self.reply(200, CONFIG)

    def do_POST(self):
        if self.path != "/calibration-runs":
            return self.reply(404, {"error": "Unknown route"})
        try:
            size = int(self.headers.get("Content-Length", 0))
            if not 0 < size <= 8192:
                raise ValueError
            data = json.loads(self.rfile.read(size))
            run = UUID(data["session"])
            if not (isinstance(data["readings"],list) and len(data["readings"]) == 3
                    and all(type(x) in (int,float) and abs(x-y)<=CONFIG["tolerance"]
                            for x,y in zip(data["readings"], CONFIG["distances"]))
                    and 0 <= data["duration"] < 86400 and type(data["errors"]) is int and data["errors"]>=0):
                raise ValueError
        except (ValueError, KeyError, TypeError, AttributeError):
            return self.reply(400, {"error": "Invalid calibration run"})
        RESULTS.mkdir(exist_ok=True)
        path = RESULTS / f"{run}.json"
        if path.exists():
            if json.loads(path.read_text()) != data:
                return self.reply(409, {"error": "Conflicting session"})
            return self.reply(200, {"session": str(run)})
        path.write_text(json.dumps(data, indent=2))
        self.reply(201, {"session": str(run)})

if __name__ == "__main__":
    HTTPServer(("127.0.0.1", 18765), CalibrationAPI).serve_forever()
