# -*- coding: utf-8 -*-
"""Генератор презентации на защиту курсового проекта.

Запуск:  .venv_docs/bin/python docs/pres/build_pres.py
Результат: docs/pres/Презентация_на_защиту.pptx

Оформление повторяет стиль программы: бирюзовый акцент (RGB 15, 118, 110),
светлый фон (RGB 238, 249, 246), шрифт Segoe UI.
"""
import os

from pptx import Presentation
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_SHAPE
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.util import Cm, Pt

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
PZ_IMG = os.path.join(ROOT, "docs", "pz", "img")
IMG = os.path.join(HERE, "img")
OUT = os.path.join(HERE, "Презентация_на_защиту.pptx")

TEAL = RGBColor(0x0F, 0x76, 0x6E)
TEAL_LIGHT = RGBColor(0xAF, 0xDB, 0xD4)
BG = RGBColor(0xEE, 0xF9, 0xF6)
DARK = RGBColor(0x21, 0x3D, 0x39)
WHITE = RGBColor(0xFF, 0xFF, 0xFF)
GRAY = RGBColor(0x58, 0x7A, 0x75)

FONT = "Segoe UI"

TOPIC = ("Объектно-ориентированное программное средство расчёта "
         "экономических показателей автоматизированной системы «Бассейн ПолесГУ»")
DISCIPLINE = "Объектно-ориентированное проектирование и программирование"


# ---------------------------------------------------------------- графика
def build_chart():
    """Демонстрационная диаграмма выручки по месяцам (стиль программы)."""
    import matplotlib
    matplotlib.use("Agg")
    import matplotlib.pyplot as plt

    os.makedirs(IMG, exist_ok=True)

    months = ["Сент.", "Окт.", "Ноя.", "Дек.", "Янв.", "Февр."]
    revenue = [3120, 3480, 3260, 4010, 3720, 4290]

    fig, ax = plt.subplots(figsize=(6.2, 3.2), dpi=150)
    bars = ax.bar(months, revenue, color="#0F766E", width=0.62)
    ax.bar_label(bars, fmt="%.0f", fontsize=8, color="#213D39")
    ax.set_ylabel("выручка, руб.", fontsize=9, color="#213D39")
    ax.spines[["top", "right"]].set_visible(False)
    ax.spines[["left", "bottom"]].set_color("#AFDBD4")
    ax.tick_params(colors="#213D39", labelsize=9)
    ax.set_ylim(0, max(revenue) * 1.18)
    fig.tight_layout()
    path = os.path.join(IMG, "revenue_demo.png")
    fig.savefig(path, transparent=False, facecolor="white")
    plt.close(fig)
    return path


# ---------------------------------------------------------------- слайды
def add_slide(prs):
    slide = prs.slides.add_slide(prs.slide_layouts[6])
    bg = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, 0,
                                prs.slide_width, prs.slide_height)
    bg.fill.solid()
    bg.fill.fore_color.rgb = BG
    bg.line.fill.background()
    bg.shadow.inherit = False
    return slide


def title_bar(slide, prs, text):
    bar = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, 0,
                                 prs.slide_width, Cm(2.6))
    bar.fill.solid()
    bar.fill.fore_color.rgb = TEAL
    bar.line.fill.background()
    bar.shadow.inherit = False

    tf = bar.text_frame
    tf.word_wrap = True
    tf.margin_left = Cm(1.2)
    tf.margin_top = Cm(0.3)
    p = tf.paragraphs[0]
    p.alignment = PP_ALIGN.LEFT
    run = p.add_run()
    run.text = text
    run.font.name = FONT
    run.font.size = Pt(24)
    run.font.bold = True
    run.font.color.rgb = WHITE
    return bar


def textbox(slide, left, top, width, height):
    box = slide.shapes.add_textbox(left, top, width, height)
    tf = box.text_frame
    tf.word_wrap = True
    return box


def para(tf, text, size=16, bold=False, color=DARK, first=False,
         bullet=False, align=PP_ALIGN.LEFT, space_after=6):
    p = tf.paragraphs[0] if first else tf.add_paragraph()
    p.alignment = align
    p.space_after = Pt(space_after)
    run = p.add_run()
    run.text = ("– " if bullet else "") + text
    run.font.name = FONT
    run.font.size = Pt(size)
    run.font.bold = bold
    run.font.color.rgb = color
    return p


def footer(slide, prs, n):
    box = textbox(slide, prs.slide_width - Cm(2.2), prs.slide_height - Cm(1.1),
                  Cm(1.8), Cm(0.9))
    tf = box.text_frame
    para(tf, str(n), size=11, color=GRAY, first=True, align=PP_ALIGN.RIGHT)


def card(slide, left, top, width, height):
    box = slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top,
                                 width, height)
    box.fill.solid()
    box.fill.fore_color.rgb = WHITE
    box.line.color.rgb = TEAL_LIGHT
    box.line.width = Pt(1)
    box.shadow.inherit = False
    tf = box.text_frame
    tf.word_wrap = True
    tf.margin_left = Cm(0.6)
    tf.margin_right = Cm(0.6)
    tf.margin_top = Cm(0.5)
    return tf


def build():
    chart = build_chart()

    prs = Presentation()
    prs.slide_width = Cm(33.87)
    prs.slide_height = Cm(19.05)
    n = 0

    # ---------- 1. Титул ----------
    n += 1
    slide = add_slide(prs)
    band = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, Cm(6.2),
                                  prs.slide_width, Cm(8.2))
    band.fill.solid()
    band.fill.fore_color.rgb = TEAL
    band.line.fill.background()
    band.shadow.inherit = False

    tf = textbox(slide, Cm(2.5), Cm(1.8), Cm(28.9), Cm(3.6)).text_frame
    para(tf, "КУРСОВОЙ ПРОЕКТ", size=22, bold=True, color=TEAL, first=True,
         align=PP_ALIGN.CENTER)
    para(tf, "по дисциплине «%s»" % DISCIPLINE, size=15, color=GRAY,
         align=PP_ALIGN.CENTER)

    tf = textbox(slide, Cm(2.5), Cm(7.0), Cm(28.9), Cm(6.6)).text_frame
    para(tf, TOPIC, size=22, bold=True, color=WHITE, first=True,
         align=PP_ALIGN.CENTER)

    tf = textbox(slide, Cm(7), Cm(15.2), Cm(20), Cm(3.4)).text_frame
    para(tf, "Выполнил: студент группы ______________", size=15, color=DARK,
         first=True, align=PP_ALIGN.LEFT)
    para(tf, "Научный руководитель: ___________________", size=15, color=DARK,
         align=PP_ALIGN.LEFT)
    para(tf, "Пинск, 2026", size=14, bold=True, color=TEAL,
         align=PP_ALIGN.CENTER)

    # ---------- 2. Цель и задачи ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Цель и задачи курсового проекта")
    tf = card(slide, Cm(1.2), Cm(3.4), Cm(31.5), Cm(3.4))
    para(tf, "Цель: разработать объектно-ориентированное программное средство "
             "расчёта экономических показателей автоматизированной системы "
             "«Бассейн ПолесГУ».", size=16, bold=True, first=True)
    tf = textbox(slide, Cm(1.6), Cm(7.4), Cm(31), Cm(10.6)).text_frame
    para(tf, "Задачи:", size=16, bold=True, first=True)
    for item in (
        "выполнить объектно-ориентированный анализ предметной области;",
        "спроектировать структуры данных и построить схему классов;",
        "спроектировать диалоговый интерфейс и структуру меню;",
        "реализовать программное средство на языке C# (Windows Forms): "
        "справочники, продажи, расходы, абонементы, расписание, статистику;",
        "реализовать поиск, сортировку, обработку исключений, отчёты, CSV, "
        "резервное копирование и журнал действий;",
        "провести тестирование и оформить пояснительную записку.",
    ):
        para(tf, item, size=15, bullet=True)
    footer(slide, prs, n)

    # ---------- 3. Объект и предмет ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Объект и предмет исследования")
    tf = card(slide, Cm(1.2), Cm(3.6), Cm(15.2), Cm(11.5))
    para(tf, "Объект исследования", size=17, bold=True, color=TEAL, first=True)
    para(tf, "Хозяйственные процессы бассейна ПолесГУ:", size=14)
    for item in ("ведение справочников клиентов и услуг;",
                 "оформление продаж и учёт расходов;",
                 "абонементное обслуживание и секционная работа;",
                 "анализ финансово-хозяйственной деятельности."):
        para(tf, item, size=14, bullet=True)
    tf = card(slide, Cm(17.4), Cm(3.6), Cm(15.2), Cm(11.5))
    para(tf, "Предмет исследования", size=17, bold=True, color=TEAL, first=True)
    para(tf, "Средства и методы объектно-ориентированной разработки "
             "программного средства расчёта экономических показателей "
             "на языке C# с использованием технологии Windows Forms.",
         size=14)
    para(tf, "Методы: ОО-анализ и проектирование (UML), программирование "
             "на C#, функциональное тестирование.", size=14)
    footer(slide, prs, n)

    # ---------- 4. Функции системы ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Функции программного средства")
    tf = textbox(slide, Cm(1.6), Cm(3.4), Cm(31), Cm(14.5)).text_frame
    for item in (
        "справочник клиентов: три категории (студент — скидка 30 %, "
        "сотрудник — 20 %, сторонний — без скидки);",
        "справочник услуг, журнал продаж с автоматическим расчётом скидки "
        "и печатью кассового чека;",
        "учёт операционных расходов;",
        "абонементные карточки с контролем посещений и автостатусом;",
        "расписание секций с записью клиентов и контролем лимита мест;",
        "экономические показатели за произвольный период (8 показателей);",
        "статистика: диаграммы GDI+, топ клиентов, выгрузка CSV;",
        "поиск (не менее 3 параметров), сортировка (не менее 2 параметров);",
        "файловое хранение данных (JSON), резервное копирование, "
        "журнал действий пользователя;",
        "вход по логину и паролю, разграничение прав администратора и кассира.",
    ):
        para(tf, item, size=15, bullet=True, first=(item.startswith("справочник клиентов")))
    footer(slide, prs, n)

    # ---------- 5. Схема классов ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Проектирование: схема классов")
    slide.shapes.add_picture(os.path.join(PZ_IMG, "class_diagram.png"),
                             Cm(1.2), Cm(3.2), width=Cm(21.5))
    tf = card(slide, Cm(23.4), Cm(3.6), Cm(9.2), Cm(12.5))
    para(tf, "Три группы классов:", size=15, bold=True, color=TEAL, first=True)
    for item in ("доменные классы предметной области (клиенты, услуги, "
                 "продажи, расходы);",
                 "классы расчёта и поиска (FinancialCalculator, DataQuery, "
                 "TextReportBuilder);",
                 "классы хранения данных (AppData, DataManager, "
                 "ClientJsonConverter)."):
        para(tf, item, size=13, bullet=True)
    footer(slide, prs, n)

    # ---------- 6. Иерархия клиентов ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Иерархия клиентов: наследование и полиморфизм")
    tf = card(slide, Cm(1.2), Cm(3.6), Cm(15.2), Cm(11.8))
    para(tf, "Класс Client — абстрактный базовый класс", size=16, bold=True,
         color=TEAL, first=True)
    for item in ("виртуальный метод GetDiscount();",
                 "StudentClient : Client — скидка 30 %;",
                 "StaffClient : Client — скидка 20 %;",
                 "ExternalClient : Client — без скидки;",
                 "каждый наследник переопределяет GetDiscount."):
        para(tf, item, size=14, bullet=True)
    tf = card(slide, Cm(17.4), Cm(3.6), Cm(15.2), Cm(11.8))
    para(tf, "Полиморфизм в действии", size=16, bold=True, color=TEAL, first=True)
    para(tf, "В конструкторе Sale вызывается client.GetDiscount() — "
             "продажа не знает, кто перед ней: студент, сотрудник или "
             "сторонний посетитель.", size=14)
    para(tf, "Все денежные величины — тип decimal (точность финансовых "
             "расчётов). Свойства с проверкой данных — инкапсуляция.", size=14)
    footer(slide, prs, n)

    # ---------- 7. Хранение данных ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Хранение данных: файловая база JSON")
    tf = card(slide, Cm(1.2), Cm(3.6), Cm(15.2), Cm(11.8))
    para(tf, "Не СУБД — файловое хранилище (по заданию):", size=15,
         bold=True, color=TEAL, first=True)
    for item in ("pool_data.json — клиенты, услуги, продажи, расходы;",
                 "subscriptions.json — абонементные карточки;",
                 "schedule_data.json — секции и записи;",
                 "operations.log — журнал действий;",
                 "backups/ — резервные копии (до 10)."):
        para(tf, item, size=14, bullet=True)
    tf = card(slide, Cm(17.4), Cm(3.6), Cm(15.2), Cm(11.8))
    para(tf, "Класс DataManager", size=15, bold=True, color=TEAL, first=True)
    for item in ("загрузка при старте, сохранение после каждой операции;",
                 "полиморфная сериализация клиентов (ClientJsonConverter): "
                 "поле Category определяет класс-наследник;",
                 "ошибки файлов — собственное исключение PoolDataException."):
        para(tf, item, size=14, bullet=True)
    footer(slide, prs, n)

    # ---------- 8. Интерфейс ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Интерфейс программного средства")
    tf = textbox(slide, Cm(1.6), Cm(3.2), Cm(31), Cm(3.2)).text_frame
    para(tf, "Окно входа (логин и пароль) → главное окно с восемью "
             "модулями и меню → модульные окна. Единый стиль: бирюзовые "
             "кнопки с подсветкой при наведении, таблицы с русскими "
             "заголовками, строка состояния.", size=14, first=True)
    for left in (Cm(1.2), Cm(17.4)):
        box = slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left,
                                     Cm(6.8), Cm(15.2), Cm(9.4))
        box.fill.solid()
        box.fill.fore_color.rgb = WHITE
        box.line.color.rgb = TEAL_LIGHT
        box.shadow.inherit = False
        tf = box.text_frame
        tf.word_wrap = True
        para(tf, "[ снимок экрана ]", size=14, color=GRAY, first=True,
             align=PP_ALIGN.CENTER, space_after=4)
        para(tf, "вставить скриншот программы: главное окно", size=12,
             color=GRAY, align=PP_ALIGN.CENTER)
        para(tf, "или модуль «Продажи» с чеком", size=12, color=GRAY,
             align=PP_ALIGN.CENTER)
    footer(slide, prs, n)

    # ---------- 9. Индивидуальное задание ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Индивидуальное задание: экономические показатели")
    tf = card(slide, Cm(1.2), Cm(3.6), Cm(13.5), Cm(12.6))
    para(tf, "8 показателей за любой период:", size=15, bold=True,
         color=TEAL, first=True)
    for item in ("выручка; расходы; прибыль;",
                 "рентабельность, %; средний чек;",
                 "количество продаж; сумма скидок;",
                 "самая доходная услуга."):
        para(tf, item, size=14, bullet=True)
    para(tf, "Класс FinancialCalculator — статические методы расчёта, "
             "отчёт сохраняется в текстовый файл.", size=13)
    slide.shapes.add_picture(chart, Cm(15.4), Cm(4.2), width=Cm(17.2))
    tf = textbox(slide, Cm(15.4), Cm(13.2), Cm(17.2), Cm(1.2)).text_frame
    para(tf, "Диаграмма выручки по месяцам (демонстрационные данные)",
         size=12, color=GRAY, first=True, align=PP_ALIGN.CENTER)
    footer(slide, prs, n)

    # ---------- 10. Надёжность и тестирование ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Надёжность и тестирование")
    tf = textbox(slide, Cm(1.6), Cm(3.4), Cm(31), Cm(14.5)).text_frame
    for item in (
        "тестирование методом «чёрного ящика»: 25 сценариев функционального "
        "тестирования и 11 сценариев обработки ошибок — все с положительным "
        "результатом;",
        "обработка исключений: пользовательское исключение PoolDataException, "
        "сообщения на русском языке, аварийных завершений нет;",
        "защита доступа: вход по логину и паролю, роли администратора и "
        "кассира, попытки входа фиксируются в журнале;",
        "резервное копирование: автоматическая копия при выходе, хранение "
        "10 копий, восстановление из копии;",
        "журнал действий operations.log: дата, время, пользователь, действие.",
    ):
        para(tf, item, size=15, bullet=True, first=item.startswith("тестирование"))
    footer(slide, prs, n)

    # ---------- 11. Заключение ----------
    n += 1
    slide = add_slide(prs)
    title_bar(slide, prs, "Заключение")
    tf = textbox(slide, Cm(1.6), Cm(3.4), Cm(31), Cm(14.5)).text_frame
    para(tf, "Цель курсового проекта достигнута: разработано работоспособное "
             "объектно-ориентированное программное средство, реализующее все "
             "требования методических рекомендаций.", size=16, bold=True,
         first=True)
    para(tf, "Результаты:", size=16, bold=True, color=TEAL)
    for item in ("схема классов и структуры данных спроектированы и реализованы;",
                 "программа включает 11 окон, 48 исходных файлов, "
                 "файловое хранилище данных;",
                 "выполнено индивидуальное задание — расчёт восьми "
                 "экономических показателей;",
                 "проведено тестирование, оформлена пояснительная записка."):
        para(tf, item, size=15, bullet=True)
    para(tf, "Перспективы развития: SQL-хранилище, экспорт в Excel, печать "
             "абонементных карточек, напоминания об истекающих абонементах.",
         size=15)
    footer(slide, prs, n)

    # ---------- 12. Финал ----------
    n += 1
    slide = add_slide(prs)
    band = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, Cm(6.6),
                                  prs.slide_width, Cm(6.0))
    band.fill.solid()
    band.fill.fore_color.rgb = TEAL
    band.line.fill.background()
    band.shadow.inherit = False
    tf = textbox(slide, Cm(2.5), Cm(7.4), Cm(28.9), Cm(4.4)).text_frame
    para(tf, "Спасибо за внимание!", size=34, bold=True, color=WHITE,
         first=True, align=PP_ALIGN.CENTER)
    para(tf, "Вопросы?", size=20, color=TEAL_LIGHT, align=PP_ALIGN.CENTER)

    prs.save(OUT)
    print("готово:", OUT, "| слайдов:", n)


if __name__ == "__main__":
    build()
