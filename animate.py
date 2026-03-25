from pathlib import Path
import pyautogui
import time, subprocess, shutil

SCREENSHOT_DELAY = 2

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
    
    print(f"Switch to render_frame.sql now. {i} {second_string} remaining. ", end='\r', flush=True)
    time.sleep(1)


# This takes a long time to render, roughly ~2h 30m
print("\nGate Open Starto!")
for i in range(TOTAL_FRAMES):
    pyautogui.click(200, 200)
    pyautogui.hotkey("ctrl", "a")
    
    pyautogui.write(f"SELECT * FROM expand_bad_apple_frame({i});") 
    pyautogui.hotkey("shift", "enter")
    
    time.sleep(SCREENSHOT_DELAY) # Delay before screenshot
    
    # Can't use PyAutoGUI screenshot in KDE Wayland
    subprocess.run(f"spectacle -b -n -o {FRAME_FOLDER / f"frame_{i:05d}.ppm"}", shell=True) 
    time.sleep(0.3)

    print(f"Rendered frame {i + 1}/{TOTAL_FRAMES}. Saved frame.", end='\r', flush=True)


print("Finished rendering. Compiling as video using ffmpeg...")
subprocess.run(f"ffmpeg -framerate {SCREENSHOT_FPS} -i {FRAME_FOLDER / "frame_%05d.ppm"} -r {ORIG_FPS} {HOME_FOLDER / "bad_apple_posgres.mp4"}", shell=True)

# Clean up
if Path.exists(FRAME_FOLDER):
    shutil.rmtree(FRAME_FOLDER)
    

print("Finished compiling video. Removed the temporary frames folder.")