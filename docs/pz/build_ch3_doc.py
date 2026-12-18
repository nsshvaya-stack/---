#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Собирает docs/Глава_3.docx — готовую главу 3 пояснительной записки
(новая структура: 3.1 Инструменты, 3.2 классы с подпунктами, 3.3–3.5,
3.6 интерфейс с подпунктами по окнам). Файл нужен для вставки в Word.

Запуск:  .venv_docs/bin/python docs/pz/build_ch3_doc.py
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
PROJECT = os.path.join(ROOT, "PoolSystem", "PoolSystem")
OUT = os.path.join(os.path.dirname(HERE), "Глава_3.docx")

from docx import Document
from doc_helpers import Counters, setup_section, setup_styles
import content_ch3 as ch3


def main():
    doc = Document()
    setup_styles(doc)
    setup_section(doc.sections[0])
    ctx = Counters()
    ch3.build_chapter3(doc, ctx, PROJECT)
    doc.save(OUT)
    print("OK", OUT)
    print("рисунков:", ctx.total_figures, "таблиц:", ctx.total_tables)


if __name__ == "__main__":
    main()
