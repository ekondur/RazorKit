"""Generate page metadata and share cards locally, including offline builds."""
from html import escape, unescape
from pathlib import Path
import re
from urllib.parse import unquote, urljoin, urlsplit

from mkdocs.exceptions import PluginError
from PIL import Image, ImageDraw, ImageFont

SECTIONS = {"datatables": "DataTables", "chartjs": "Chart.js", "sweetalert2": "SweetAlert2",
            "tomselect": "Tom Select", "api": "API reference", "recipes": "Recipes",
            "guides": "Guides", "releases": "Releases", "playground": "Playground"}


def font(size):
    try:
        return ImageFont.truetype("DejaVuSans-Bold.ttf", size)
    except OSError:
        return ImageFont.load_default(size=size)


def card(path, section, title):
    path.parent.mkdir(parents=True, exist_ok=True)
    image = Image.new("RGB", (1200, 630), "#151b39")
    draw = ImageDraw.Draw(image)
    for i in range(14):
        r = 100 + i * 24
        draw.ellipse((1120-r, 80-r, 1120+r, 80+r), outline="#353874", width=4)
    draw.rounded_rectangle((72, 68, 132, 128), radius=14, fill="#7064ed")
    draw.text((87, 74), "R", font=font(38), fill="white")
    draw.text((156, 73), "RazorKit", font=font(40), fill="white")
    draw.text((74, 209), section.upper(), font=font(27), fill="#81e4d3")
    face = font(70)
    lines = [""]
    for word in title.split():
        line = (lines[-1] + " " + word).strip()
        if draw.textlength(line, font=face) > 1040:
            lines.append(word)
        else:
            lines[-1] = line
    draw.multiline_text((70, 265), "\n".join(lines), font=face, fill="white", spacing=10)
    draw.text((74, 530), "ASP.NET MVC   /   ASP.NET Core", font=font(28), fill="#c4c7ff")
    image.save(path)


def on_page_content(html, page, config, files):
    def label(match):
        target = urlsplit(unescape(match[1]))
        topic = unquote(target.fragment or target.path.rstrip("/").split("/")[-1] or target.netloc)
        name = f"Reference for {topic.removesuffix('.html')} on {target.netloc}"
        return f'<a aria-label="{escape(name)}" ' + match[0][3:]

    return re.sub(r'<a href="(https?://[^"]+)">(?=<span class="twemoji"><svg[^<]*.*?</svg></span></a>)',
                  label, html)


def on_post_page(output, page, config):
    description = page.meta.get("description")
    if not description:
        raise PluginError(f"Add a description to {page.file.src_uri}")
    parts = page.file.src_uri.split("/")
    section = SECTIONS.get(parts[0], "Documentation")
    title = "Razor helpers for ASP.NET MVC" if page.is_homepage else page.title
    if len(parts) > 2:
        title = parts[1].title() + " · " + title
    heading = title if section in title or page.is_homepage else f"{title} · {section}"
    heading += " | RazorKit"
    image = "assets/social/" + page.file.src_uri.removesuffix(".md") + ".png"
    card(Path(config.site_dir) / image, section, title)
    metadata = {
        "og:type": "website", "og:site_name": config.site_name, "og:title": heading,
        "og:description": description, "og:url": page.canonical_url,
        "og:image": urljoin(config.site_url, image), "og:image:width": "1200",
        "og:image:height": "630", "og:image:alt": heading,
        "twitter:card": "summary_large_image", "twitter:title": heading,
        "twitter:description": description, "twitter:image": urljoin(config.site_url, image)
    }
    tags = []
    for key, value in metadata.items():
        attr = "property" if key.startswith("og:") else "name"
        tags.append(f'<meta {attr}="{key}" content="{escape(value)}">')
    output = re.sub(r"<title>.*?</title>", f"<title>{escape(heading)}</title>", output, count=1)
    output = output.replace('data-md-component="search" role="dialog"',
                            'data-md-component="search" role="dialog" aria-label="Search documentation"')
    return output.replace("</head>", "\n".join(tags) + "\n</head>", 1)
