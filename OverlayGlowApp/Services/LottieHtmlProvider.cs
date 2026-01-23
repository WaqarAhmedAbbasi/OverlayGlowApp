using System;
using System.IO;

namespace OverlayGlowApp.Services
{
    public static class LottieHtmlProvider
    {
        public static string GenerateHtml(bool autoplay)
        {
            string jsonPath = Path.Combine(AppContext.BaseDirectory, "Assets", "overlay-glow.json");
            if (!File.Exists(jsonPath))
                throw new FileNotFoundException("Lottie JSON not found", jsonPath);

            string json = File.ReadAllText(jsonPath)
                .Replace("\r", "")
                .Replace("\n", "");

            return $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'/>
<script src='https://cdnjs.cloudflare.com/ajax/libs/lottie-web/5.12.2/lottie.min.js'></script>
<style>
html, body {{
    margin: 0;
    width: 100%;
    height: 100%;
    background: transparent;
    overflow: hidden;
}}
#anim {{
    width: 100%;
    height: 100%;
}}
</style>
</head>
<body>
<div id='anim'></div>

<script>
var animation = lottie.loadAnimation({{
    container: document.getElementById('anim'),
    renderer: 'svg',
    loop: true,
    autoplay: {(autoplay ? "true" : "false")},
    animationData: {json}
}});

function playAnimation() {{
    if(animation) animation.play();
}}

function stopAnimation() {{
    if(animation) animation.stop();
}}

function replayAnimation() {{
    if(animation) {{
        animation.stop();
        animation.play();
    }}
}}
</script>
</body>
</html>";
        }
    }
}
