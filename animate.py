import pyautogui, time

FPS = 30
INV_FPS = 1 / FPS
TOTAL_FRAMES = 6572 # From setup

for i in range(5, 0, -1):
    second_string = "seconds" if i > 1 else "second"
    
    print(f"Switch to render_frame.sql now. It will take {i} {second_string} to start. ", end='\r', flush=True)
    time.sleep(1)

print("\nGate Open Starto!")
for i in range(TOTAL_FRAMES):
    time.sleep(INV_FPS)
    pyautogui.click(200, 200)
    pyautogui.hotkey("ctrl", "a")
    pyautogui.write(f"SELECT * FROM expand_bad_apple_frame({i});")
    pyautogui.hotkey("ctrl", "a")
    
    # SQLTools Specific
    pyautogui.hotkey("ctrl", "e")
    pyautogui.hotkey("ctrl", "e")
    
    print(f"Rendered frame {i + 1}/{TOTAL_FRAMES}. ", end='\r', flush=True)