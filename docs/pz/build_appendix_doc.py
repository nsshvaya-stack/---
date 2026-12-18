#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Собирает docs/Приложения.docx — приложения А (текст программы, листинги)
и Б (иллюстрации) пояснительной записки. Файл нужен для вставки в Word.

Запуск:  .venv_docs/bin/python docs/pz/build_appendix_doc.py
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
PROJECT = os.path.join(ROOT, "PoolSystem", "PoolSystem")
OUT = os.path.join(os.path.dirname(HERE), "Приложения.docx")

from docx import Document
from doc_helpers import setup_section, setup_styles
import content_back as back


def main():
    doc = Document()
    setup_styles(doc)
    setup_section(doc.sections[0])
    back.build_appendices(doc, PROJECT)
    doc.save(OUT)
    print("OK", OUT)


if __name__ == "__main__":
    main()
