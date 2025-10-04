# 提取无声视频
ffmpeg -y -i "demo.mp4" -an -vcodec copy "demo-na.mp4"

# 提取wav音频并以16khz输出，语音识别需要wav文件
# 提取mp3 ffmpeg -y -i "demo.mp4" -acodec libmp3lame -ar 16000 "demo-en.mp3"
ffmpeg -y -i "demo.mp4" -acodec pcm_s16le -ar 16000 "demo-en.wav"

# 音频识别生成demo-en.srt

# demo-en.srt 翻译 生成 demo-zh.srt

# demo-zh.srt 合成配音音频
edge-srt-to-speech --voice "zh-CN-XiaoxiaoNeural" "demo-zh.srt" "demo-zh.mp3"

# 合并无声视频和配音音频
# ffmpeg -y -i "demo-na.mp4" -i "demo-zh.mp3" -c:v copy -c:a aac -strict experimental "output.mp4"
ffmpeg -y -i "demo-na.mp4" -i "demo-zh.mp3" -vcodec copy -acodec aac -strict experimental "output.mp4"

# 合并视频、音频、以及字幕
# ffmpeg -y -i "demo-na.mp4" -i "demo-zh.mp3" -i "demo-zh.srt" -vcodec copy -acodec copy -strict experimental -c:s mov_text "output.mp4"
ffmpeg -y
    -i "demo-na.mp4"
    -i "demo-zh.mp3"
    -i "demo-zh.srt"
    -i "demo-en.srt"
    -map 0 -dn -ignore_unknown -map -0:s
    -map 1 -dn -ignore_unknown -map -1:s
    -map 2:0 -metadata:s:s:0 "language=zho"
    -map 3:0 -metadata:s:s:1 "language=eng"
    -vcodec copy
    -acodec copy
    -strict experimental
    -c:s mov_text "output.mp4"