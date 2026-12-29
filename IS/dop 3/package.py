"""Собрать архив исходников без окружения, секретов и состояния."""

from pathlib import Path
from zipfile import ZIP_DEFLATED, ZipFile

ROOT = Path(__file__).resolve().parent
FILES = ["task.md", "README.md", "REPORT.md", "requirements.txt", "requirements-clips.txt",
         "requirements-grades.txt", "GRADES.md", "mail.example.toml", ".env.example", ".gitignore", "serve.py", "package.py"]
DIRECTORIES = ["uni_agent", "grade_bot", "rules", "deploy", "tests", "grade_tests", "skills"]

if __name__ == "__main__":
    output = ROOT / "outputs" / "uni-agent.zip"
    output.parent.mkdir(exist_ok=True)
    with ZipFile(output, "w", ZIP_DEFLATED) as archive:
        for path in [ROOT / name for name in FILES]:
            archive.write(path, path.relative_to(ROOT))
        for directory in DIRECTORIES:
            for path in sorted((ROOT / directory).rglob("*")):
                if path.is_file() and path.suffix in {".py", ".clp", ".md", ".yaml", ".service", ".timer"}:
                    archive.write(path, path.relative_to(ROOT))
    print(output)
