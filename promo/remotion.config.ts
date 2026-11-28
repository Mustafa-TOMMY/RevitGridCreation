import { Config } from "@remotion/cli/config";

Config.setVideoImageFormat("jpeg");
Config.setOverwriteOutput(true);
// The sandboxed download of Remotion's own headless Chrome shell doesn't
// complete in this environment - reuse the system's installed Chrome instead.
Config.setBrowserExecutable("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe");
