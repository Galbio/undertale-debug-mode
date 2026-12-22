import os
import sys

SOURCE_FOLDER = "source"
OUTPUT_FILE = "debug_mode.csx"
TEMPLATE_FILE = os.path.join("patcher_modules", "templates", "debug_mode_template.csx")

os.chdir(os.path.dirname(os.path.realpath(sys.argv[0])))
class Context:
    OWD = os.path.abspath('.')
    CWD = '.'
