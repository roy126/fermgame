from PIL import Image, ImageDraw, ImageFont, ImageFilter
import os

names = [
    "farmhouse", "barn", "silo", "market", "notice_board", "bakery",
    "dairy", "sugar_mill", "textile_mill", "feed_mill", "wheat", "corn",
    "carrot", "tomato", "cotton", "tree", "spruce", "blossom_tree",
    "bush", "rocks", "crate_apples", "crate_milk", "crate_eggs", "hay_bale",
    "barrel", "bench", "lamp", "flower_cart", "well", "windmill",
    "fence_white", "fence_wood", "fence_stone", "path_dirt", "path_stone", "truck",
    "tractor", "cow", "chicken", "pig", "crate", "gift",
]

labels = {
    "farmhouse": "Дом фермера",
    "barn": "Амбар",
    "silo": "Силос",
    "market": "Рынок",
    "notice_board": "Доска объявлений",
    "bakery": "Пекарня",
    "dairy": "Молочная ферма",
    "sugar_mill": "Сахарный завод",
    "textile_mill": "Ткацкая фабрика",
    "feed_mill": "Кормовой завод",
    "wheat": "Пшеница",
    "corn": "Кукуруза",
    "carrot": "Морковь",
    "tomato": "Помидоры",
    "cotton": "Хлопок",
    "tree": "Дерево",
    "spruce": "Ель",
    "blossom_tree": "Цветущее дерево",
    "bush": "Куст",
    "rocks": "Камни",
    "crate_apples": "Ящики с яблоками",
    "crate_milk": "Молоко",
    "crate_eggs": "Яйца",
    "hay_bale": "Сено",
    "barrel": "Бочка",
    "bench": "Скамейка",
    "lamp": "Фонарь",
    "flower_cart": "Цветочная тележка",
    "well": "Колодец",
    "windmill": "Мельница",
    "fence_white": "Белый забор",
    "fence_wood": "Забор",
    "fence_stone": "Каменный забор",
    "path_dirt": "Дорожка (земля)",
    "path_stone": "Дорожка (камень)",
    "truck": "Грузовик",
    "tractor": "Трактор",
    "cow": "Корова",
    "chicken": "Курица",
    "pig": "Свинья",
    "crate": "Ящики",
    "gift": "Подарок",
}

src = r"D:/Work/game4/Art/Blender/renders"
out = r"D:/Work/game4/Art/Blender/contact_sheet_final.png"
cols, rows = 6, 7
cell_w, cell_h = 400, 400
head = 120
margin_x = 40
canvas_w = margin_x * 2 + cols * cell_w
canvas_h = head + rows * cell_h + 30
bg = (244, 239, 226, 255)

canvas = Image.new("RGBA", (canvas_w, canvas_h), bg)
draw = ImageDraw.Draw(canvas)

font_path = r"C:\Windows\Fonts\arial.ttf"
font = ImageFont.truetype(font_path, 22)
title_font = ImageFont.truetype(font_path, 40)

draw.text((margin_x, 35), "FermGame — модели с текстурами", font=title_font, fill=(73, 52, 34, 255))

for idx, name in enumerate(names):
    r, c = divmod(idx, cols)
    cx = margin_x + c * cell_w + cell_w // 2
    cy = head + r * cell_h + cell_h // 2

    path = os.path.join(src, name + ".png")
    if not os.path.exists(path):
        continue

    im = Image.open(path).convert("RGBA")
    bbox = im.getbbox()
    if bbox:
        im = im.crop(bbox)

    maxw, maxh = 310, 270
    scale = min(maxw / im.width, maxh / im.height)
    im = im.resize((max(1, int(im.width * scale)), max(1, int(im.height * scale))), Image.LANCZOS)

    alpha = im.getchannel("A")
    shadow = Image.new("RGBA", im.size, (0, 0, 0, 0))
    shadow.putalpha(alpha.point(lambda a: int(a * 0.35)))
    shadow = shadow.filter(ImageFilter.GaussianBlur(10))

    sx = cx - im.width // 2
    sy = cy - im.height // 2 - 10
    canvas.alpha_composite(shadow, (sx + 6, sy + 18))
    canvas.alpha_composite(im, (sx, sy))

    label = labels.get(name, name)
    tw = draw.textlength(label, font=font)
    draw.text((cx - tw / 2, cy + 155), label, font=font, fill=(64, 45, 30, 255))

canvas.convert("RGB").save(out, quality=95)
print(out, canvas.size)
