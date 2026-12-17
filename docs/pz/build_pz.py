# -*- coding: utf-8 -*-
"""Сборка пояснительной записки курсового проекта в .docx.

Запуск:  .venv_docs/bin/python docs/pz/build_pz.py
Результат: docs/pz/Пояснительная_записка_курсовой_проект.docx
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
PROJECT = os.path.join(ROOT, "PoolSystem", "PoolSystem")
IMG_DIR = os.path.join(HERE, "img")
OUT = os.path.join(HERE, "Пояснительная_записка_курсовой_проект.docx")

from docx import Document
from docx.enum.section import WD_SECTION

import diagrams
from doc_helpers import (Counters, add_continuation_header,
                         add_page_number_footer, set_page_numbering_start,
                         setup_section, setup_styles)
import content_front as front
import content_ch1 as ch1
import content_ch2 as ch2
import content_ch3 as ch3
import content_back as back


def main():
    print("== построение диаграмм ==")
    paths = diagrams.build_all()
    print(paths)

    doc = Document()
    setup_styles(doc)
    section = doc.sections[0]
    setup_section(section)
    # титульный лист и бланк задания не нумеруются; бланк задания
    # не входит в общее число страниц, поэтому нумерация не сбивается

    ctx = Counters()

    # --- фронтальная часть (содержимое реферата подставится в самом конце) ---
    front.build_title_page(doc)
    front.build_task_sheet(doc)

    # --- основная часть: нумерация продолжается от титульного листа (стр. 1),
    #     поэтому первая страница текста — страница 2 ---
    section = doc.add_section(WD_SECTION.NEW_PAGE)
    setup_section(section)
    add_page_number_footer(section)
    set_page_numbering_start(section, 2)

    abstract_p = front.abstract_paragraph(doc)
    front.build_toc(doc)
    front.build_introduction(doc)

    # --- главы ---
    ch1.build_chapter1(doc, ctx, IMG_DIR)
    ch2.build_chapter2(doc, ctx, IMG_DIR)
    ch3.build_chapter3(doc, ctx, PROJECT)
    back.build_chapter4(doc, ctx)
    back.build_conclusion(doc)
    back.build_sources(doc, ctx)

    # --- реферат: подстановка итоговых счетчиков ---
    text = front.ABSTRACT_TEMPLATE.format(
        pages="около 40", figures=ctx.total_figures,
        tables=ctx.total_tables, sources=ctx.total_sources)
    abstract_p.clear()
    abstract_p.add_run(text)

    # --- приложения (каждое — с колонтитулом «Продолжение приложения X») ---
    section = doc.add_section(WD_SECTION.NEW_PAGE)
    setup_section(section)
    add_continuation_header(section, "Продолжение приложения А")
    back.build_appendices(doc, PROJECT)

    doc.save(OUT)
    print("== готово ==", OUT)
    print("рисунков:", ctx.total_figures, " таблиц:", ctx.total_tables,
          " листингов:", ctx.total_listings, " источников:", ctx.total_sources)


if __name__ == "__main__":
    main()
