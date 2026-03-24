from pathlib import Path
import pyautogui
import time, subprocess, shutil

SCRIPT_FPS = 4 # Speed of pasting and running the sql command
SCRIPT_SPF = 1 / SCRIPT_FPS # Seconds per frame

# Bad Apple FPS
ORIG_FPS = 30
SCREENSHOT_FPS = 14
TOTAL_FRAMES = 3067 # From setup, at 14 fps

# Can adjust home folder if necessary
HOME_FOLDER = Path("~").expanduser()
FRAME_FOLDER = HOME_FOLDER / "frames"

# Create temp frames folder
if not Path.exists(FRAME_FOLDER):
    Path.mkdir(FRAME_FOLDER)


for i in range(5, 0, -1):
    second_string = "seconds" if i > 1 else "second"
    
    print(f"Switch to render_frame.sql now. It will take {i} {second_string} to start. ", end='\r', flush=True)
    time.sleep(1)


print("\nGate Open Starto!")
for i in range(0, 500):
    time.sleep(SCRIPT_SPF)
    pyautogui.click(200, 200)
    pyautogui.hotkey("ctrl", "a")
    
    pyautogui.write(f"SELECT * FROM expand_bad_apple_frame({i});") 
    pyautogui.hotkey("shift", "enter")
    
    time.sleep(0.2) # Delay before screenshot
    
    # Can't use PyAutoGUI screenshot in KDE Wayland
    subprocess.run(f"spectacle -b -n -o {FRAME_FOLDER / f"frame_{i:05d}.ppm"}", shell=True) 

    print(f"Rendered frame {i + 1}/{TOTAL_FRAMES}. Saved frame.", end='\r', flush=True)


print("Finished rendering. Compiling as video using ffmpeg...")

# Clean up
# if Path.exists(FRAME_FOLDER):
#     shutil.rmtree(FRAME_FOLDER)