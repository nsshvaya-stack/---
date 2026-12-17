# -*- coding: utf-8 -*-
"""Вспомогательные функции оформления пояснительной записки.

Оформление выполнено в соответствии с разделом 4 методических рекомендаций:
поля (верх 2 см, низ 2 см, левое 3 см, правое 1,5 см), основной текст —
Times New Roman 14 pt с абзацным отступом 1,25 см, таблицы — TNR 12 pt
с межстрочным интервалом 18 pt, заголовки 16/14 pt.
"""
from docx.enum.section import WD_SECTION
from docx.enum.style import WD_STYLE_TYPE
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_COLOR_INDEX, WD_LINE_SPACING
from docx.oxml.ns import qn
from docx.oxml import OxmlElement
from docx.shared import Cm, Pt, RGBColor

BODY_FONT = "Times New Roman"
CODE_FONT = "Consolas"
ACCENT = RGBColor(0x1F, 0x38, 0x64)

_ALIGN = {
    "left": WD_ALIGN_PARAGRAPH.LEFT,
    "center": WD_ALIGN_PARAGRAPH.CENTER,
    "right": WD_ALIGN_PARAGRAPH.RIGHT,
    "justify": WD_ALIGN_PARAGRAPH.JUSTIFY,
}


def _set_run_font(run, name=BODY_FONT, size=None, bold=None, italic=None, color=None):
    run.font.name = name
    rpr = run._element.get_or_add_rPr()
    rfonts = rpr.get_or_add_rFonts()
    for attr in ("w:asciiTheme", "w:hAnsiTheme", "w:eastAsiaTheme", "w:cstheme"):
        if rfonts.get(qn(attr)) is not None:
            del rfonts.attrib[qn(attr)]
    rfonts.set(qn("w:ascii"), name)
    rfonts.set(qn("w:hAnsi"), name)
    rfonts.set(qn("w:eastAsia"), name)
    if size is not None:
        run.font.size = Pt(size)
    if bold is not None:
        run.font.bold = bold
    if italic is not None:
        run.font.italic = italic
    if color is not None:
        run.font.color.rgb = color


def setup_styles(doc):
    """Настраивает стили документа под требования методических рекомендаций."""
    # ----- Основной текст -----
    normal = doc.styles["Normal"]
    normal.font.name = BODY_FONT
    normal.font.size = Pt(14)
    rpr = normal.element.get_or_add_rPr()
    rfonts = rpr.get_or_add_rFonts()
    rfonts.set(qn("w:eastAsia"), BODY_FONT)
    pf = normal.paragraph_format
    pf.line_spacing_rule = WD_LINE_SPACING.SINGLE
    pf.space_before = Pt(0)
    pf.space_after = Pt(0)

    # ----- Заголовки -----
    _configure_heading(doc.styles["Heading 1"], size=16, center=True, indent=0.0,
                       before=6, after=9)
    _configure_heading(doc.styles["Heading 2"], size=14, center=False, indent=1.25,
                       before=9, after=6)
    _configure_heading(doc.styles["Heading 3"], size=14, center=False, indent=1.25,
                       before=9, after=6)

    # ----- Стиль листинга кода -----
    code = doc.styles.add_style("CodeListing", WD_STYLE_TYPE.PARAGRAPH)
    code.base_style = doc.styles["Normal"]
    code.font.name = CODE_FONT
    code.font.size = Pt(9)
    crpr = code.element.get_or_add_rPr()
    crfonts = crpr.get_or_add_rFonts()
    for attr in ("w:asciiTheme", "w:hAnsiTheme", "w:eastAsiaTheme", "w:cstheme"):
        if crfonts.get(qn(attr)) is not None:
            del crfonts.attrib[qn(attr)]
    crfonts.set(qn("w:ascii"), CODE_FONT)
    crfonts.set(qn("w:hAnsi"), CODE_FONT)
    cpf = code.paragraph_format
    cpf.line_spacing_rule = WD_LINE_SPACING.SINGLE
    cpf.space_before = Pt(0)
    cpf.space_after = Pt(0)
    cpf.first_line_indent = Cm(0)

    # ----- Стиль подписи к рисунку -----
    caption = doc.styles.add_style("FigureCaption", WD_STYLE_TYPE.PARAGRAPH)
    caption.base_style = doc.styles["Normal"]
    caption.font.name = BODY_FONT
    caption.font.size = Pt(12)
    capf = caption.paragraph_format
    capf.alignment = WD_ALIGN_PARAGRAPH.CENTER
    capf.first_line_indent = Cm(0)
    capf.space_before = Pt(3)
    capf.space_after = Pt(9)

    # ----- Стиль подписи к таблице -----
    table_caption = doc.styles.add_style("TableCaption", WD_STYLE_TYPE.PARAGRAPH)
    table_caption.base_style = doc.styles["Normal"]
    table_caption.font.name = BODY_FONT
    table_caption.font.size = Pt(12)
    tcf = table_caption.paragraph_format
    tcf.first_line_indent = Cm(1.25)
    tcf.space_before = Pt(6)
    tcf.space_after = Pt(3)

    # ----- Стиль заглушки скриншота -----
    placeholder = doc.styles.add_style("ScreenshotPlaceholder", WD_STYLE_TYPE.PARAGRAPH)
    placeholder.base_style = doc.styles["Normal"]
    placeholder.font.name = BODY_FONT
    placeholder.font.size = Pt(12)
    placeholder.font.italic = True
    phf = placeholder.paragraph_format
    phf.alignment = WD_ALIGN_PARAGRAPH.CENTER
    phf.first_line_indent = Cm(0)
    phf.space_before = Pt(12)
    phf.space_after = Pt(12)


def _configure_heading(style, size, center, indent, before, after):
    style.font.name = BODY_FONT
    style.font.size = Pt(size)
    style.font.bold = True
    style.font.color.rgb = RGBColor(0, 0, 0)
    rpr = style.element.get_or_add_rPr()
    rfonts = rpr.get_or_add_rFonts()
    for attr in ("w:asciiTheme", "w:hAnsiTheme", "w:eastAsiaTheme", "w:cstheme"):
        if rfonts.get(qn(attr)) is not None:
            del rfonts.attrib[qn(attr)]
    rfonts.set(qn("w:ascii"), BODY_FONT)
    rfonts.set(qn("w:hAnsi"), BODY_FONT)
    rfonts.set(qn("w:eastAsia"), BODY_FONT)
    color = rpr.find(qn("w:color"))
    if color is not None:
        for attr in ("w:themeColor", "w:themeShade", "w:themeTint"):
            if color.get(qn(attr)) is not None:
                del color.attrib[qn(attr)]
        color.set(qn("w:val"), "000000")
    pf = style.paragraph_format
    pf.alignment = WD_ALIGN_PARAGRAPH.CENTER if center else WD_ALIGN_PARAGRAPH.JUSTIFY
    pf.first_line_indent = Cm(indent) if indent else Cm(0)
    pf.space_before = Pt(before)
    pf.space_after = Pt(after)
    pf.line_spacing_rule = WD_LINE_SPACING.SINGLE
    pf.keep_with_next = True


def setup_section(section):
    """Применяет поля страницы согласно методическим рекомендациям."""
    section.top_margin = Cm(2)
    section.bottom_margin = Cm(2)
    section.left_margin = Cm(3)
    section.right_margin = Cm(1.5)
    section.gutter = Cm(0)
    section.header_distance = Cm(2.5)
    section.footer_distance = Cm(2)


def body(doc, text="", align="justify", indent=True, bold=False, italic=False,
         size=14, space_after=0, space_before=0, page_break_before=False, color=None):
    """Абзац основного текста."""
    p = doc.add_paragraph()
    pf = p.paragraph_format
    pf.alignment = _ALIGN[align]
    pf.first_line_indent = Cm(1.25) if indent else Cm(0)
    pf.space_after = Pt(space_after)
    pf.space_before = Pt(space_before)
    pf.page_break_before = page_break_before
    if text:
        run = p.add_run(text)
        _set_run_font(run, size=size, bold=bold, italic=italic, color=color)
    return p


def heading(doc, text, level=1, page_break_before=False):
    """Заголовок (уровни 1–3) с нумерацией, проставляемой вручную."""
    p = doc.add_paragraph(text, style="Heading %d" % level)
    if page_break_before:
        p.paragraph_format.page_break_before = True
    return p


def bullet(doc, text, level=0):
    """Пункт маркированного/нумерованного перечисления (оформляется тире)."""
    p = doc.add_paragraph()
    pf = p.paragraph_format
    pf.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    pf.first_line_indent = Cm(1.25)
    pf.left_indent = Cm(1.25 + 1.25 * level)
    pf.space_after = Pt(0)
    run = p.add_run("– " + text)
    _set_run_font(run)
    return p


def add_image(doc, path, width_cm=16.0):
    """Вставка рисунка по центру страницы."""
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Cm(0)
    run = p.add_run()
    run.add_picture(path, width=Cm(width_cm))
    return p


def empty_line(doc, size=12):
    """Пустая строка между рисунком (таблицей) и его названием."""
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    run = p.add_run("")
    _set_run_font(run, size=size)
    return p


def figure_caption(doc, text):
    """Подпись рисунка под изображением (перед названием — пустая строка)."""
    empty_line(doc)
    p = doc.add_paragraph(style="FigureCaption")
    run = p.add_run(text)
    _set_run_font(run, size=12)
    return p


def table_caption(doc, text):
    """Надпись «Таблица X.Y – Название» перед таблицей (после названия — пустая строка)."""
    p = doc.add_paragraph(style="TableCaption")
    run = p.add_run(text)
    _set_run_font(run, size=12)
    empty_line(doc)
    return p


def appendix_heading(doc, letter, title):
    """Заголовок приложения: «ПРИЛОЖЕНИЕ А» прописными по правому краю,
    на следующей строке — наименование приложения обычным шрифтом по центру."""
    p = doc.add_paragraph(style="Heading 1")
    p.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    run = p.add_run("ПРИЛОЖЕНИЕ " + letter)
    _set_run_font(run, size=16, bold=True)
    t = doc.add_paragraph()
    t.alignment = WD_ALIGN_PARAGRAPH.CENTER
    t.paragraph_format.first_line_indent = Cm(0)
    t.paragraph_format.space_before = Pt(0)
    t.paragraph_format.space_after = Pt(6)
    tr = t.add_run(title)
    _set_run_font(tr, size=14, bold=True)
    return p


def set_page_numbering_start(section, start):
    """Начинает нумерацию страниц раздела с заданного номера."""
    sect_pr = section._sectPr
    pg = sect_pr.find(qn("w:pgNumType"))
    if pg is None:
        pg = OxmlElement("w:pgNumType")
        sect_pr.append(pg)
    pg.set(qn("w:start"), str(start))


def add_continuation_header(section, text):
    """Раздел приложения: «Продолжение приложения X» — вверху по центру начиная
    со второй страницы раздела; номер страницы — внизу по центру на всех
    страницах. Нумерация страниц продолжается от предыдущих разделов."""
    # унаследованный сброс нумерации убираем: приложения продолжают общую нумерацию
    sect_pr = section._sectPr
    pg = sect_pr.find(qn("w:pgNumType"))
    if pg is not None:
        sect_pr.remove(pg)

    section.different_first_page_header_footer = True

    # верхний колонтитул: на первой странице пусто, далее — продолжение приложения
    section.header.is_linked_to_previous = False
    p_cont = section.header.paragraphs[0]
    p_cont.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_cont = p_cont.add_run(text)
    _set_run_font(r_cont, size=12)

    section.first_page_header.is_linked_to_previous = False

    # нижний колонтитул: номер страницы на всех страницах раздела
    section.footer.is_linked_to_previous = False
    _add_page_number(section.footer.paragraphs[0])
    section.first_page_footer.is_linked_to_previous = False
    _add_page_number(section.first_page_footer.paragraphs[0])


def add_table(doc, header, rows, widths_cm=None, font_size=12, align_right_cols=()):
    """Таблица: TNR 12 pt, межстрочный интервал 18 pt, выравнивание по левому краю."""
    table = doc.add_table(rows=1 + len(rows), cols=len(header))
    table.style = "Table Grid"
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = False

    all_rows = [list(header)] + [list(r) for r in rows]
    for i, row_data in enumerate(all_rows):
        for j, cell_text in enumerate(row_data):
            cell = table.cell(i, j)
            if widths_cm:
                cell.width = Cm(widths_cm[j])
            p = cell.paragraphs[0]
            p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
            p.paragraph_format.first_line_indent = Cm(0)
            p.paragraph_format.line_spacing = Pt(18)
            p.paragraph_format.space_after = Pt(0)
            p.paragraph_format.space_before = Pt(0)
            run = p.add_run(str(cell_text))
            _set_run_font(run, size=font_size, bold=(i == 0))

    if widths_cm:
        for j, w in enumerate(widths_cm):
            for i in range(len(all_rows)):
                table.cell(i, j).width = Cm(w)
    return table


def code_listing(doc, text):
    """Листинг программного кода (шрифт Consolas 9 pt)."""
    lines = text.replace("\r\n", "\n").replace("\r", "\n").split("\n")
    for line in lines:
        p = doc.add_paragraph(style="CodeListing")
        run = p.add_run(line if line else " ")
        _set_run_font(run, name=CODE_FONT, size=9)


def screenshot_placeholder(doc, text):
    """Заглушка места для скриншота (выделена жёлтым — заменить реальным снимком)."""
    p = doc.add_paragraph(style="ScreenshotPlaceholder")
    run = p.add_run("[МЕСТО ДЛЯ СКРИНШОТА: " + text + "]")
    _set_run_font(run, size=12, italic=True)
    run.font.highlight_color = WD_COLOR_INDEX.YELLOW
    return p


def _add_field(run, instr):
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr_text = OxmlElement("w:instrText")
    instr_text.set(qn("xml:space"), "preserve")
    instr_text.text = instr
    fld_sep = OxmlElement("w:fldChar")
    fld_sep.set(qn("w:fldCharType"), "separate")
    fld_text = OxmlElement("w:t")
    fld_text.text = "…"
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    for el in (fld_begin, instr_text, fld_sep, fld_text, fld_end):
        run._r.append(el)


def _add_page_number(paragraph):
    """Поле номера страницы по центру абзаца (Times New Roman 12 pt)."""
    paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = paragraph.add_run()
    _set_run_font(run, size=12)
    _add_field(run, "PAGE")


def add_page_number_footer(section):
    """Номер страницы внизу по центру (Times New Roman 12 pt)."""
    section.footer.is_linked_to_previous = False
    _add_page_number(section.footer.paragraphs[0])


def add_toc(doc):
    """Поле оглавления (в Word обновляется по F9)."""
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    run = p.add_run()
    _set_run_font(run)
    _add_field(run, 'TOC \\o "1-3" \\h \\z \\u')
    note = doc.add_paragraph()
    note.paragraph_format.first_line_indent = Cm(0)
    note.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = note.add_run("(после открытия документа обновите оглавление: выберите его и нажмите F9)")
    _set_run_font(r, size=10, italic=True)


def new_page_section(doc):
    """Новая страница с новым разделом (для смены колонтитулов)."""
    section = doc.add_section(WD_SECTION.NEW_PAGE)
    setup_section(section)
    return section


class Counters:
    """Счётчики рисунков и таблиц для автонумерации по главам."""

    def __init__(self):
        self.figures = {}
        self.tables = {}
        self.listings = {}
        self.total_figures = 0
        self.total_tables = 0
        self.total_listings = 0
        self.total_sources = 0

    def figure(self, chapter):
        n = self.figures.get(chapter, 0) + 1
        self.figures[chapter] = n
        self.total_figures += 1
        return n

    def table(self, chapter):
        n = self.tables.get(chapter, 0) + 1
        self.tables[chapter] = n
        self.total_tables += 1
        return n

    def figure_caption(self, doc, chapter, title, width_cm=16.0):
        n = self.figure(chapter)
        return figure_caption(doc, "Рисунок %d.%d – %s" % (chapter, n, title))

    def table_caption(self, doc, chapter, title):
        n = self.table(chapter)
        return table_caption(doc, "Таблица %d.%d – %s" % (chapter, n, title))

    def _listing(self, chapter):
        n = self.listings.get(chapter, 0) + 1
        self.listings[chapter] = n
        self.total_listings += 1
        return n

    def code_listing(self, doc, chapter, title):
        """Листинг кода с автонумерованной подписью «Листинг N.M – title»."""
        n = self._listing(chapter)
        return figure_caption(doc, "Листинг %d.%d – %s" % (chapter, n, title))
