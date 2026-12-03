# -*- coding: utf-8 -*-
"""Построение графических материалов пояснительной записки:
схема классов, диаграмма взаимодействия, структура меню (matplotlib)."""
import os

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyArrowPatch, Polygon, Rectangle

plt.rcParams["font.family"] = "DejaVu Sans"

INK = "#1F3864"
LINE = "#404040"
SOFT = "#6B7A99"
BG_BOX = "#F5F7FB"
BG_HEAD = "#DDE4F0"

OUT_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "img")

LINE_H = 0.235


def _ensure_dir():
    os.makedirs(OUT_DIR, exist_ok=True)


def _box(ax, cx, y_top, w, title, stereotype=None, attrs=(), methods=(),
         title_size=10.5, item_size=9.0):
    """Рисует UML-класс; возвращает словарь с геометрией блока."""
    n_attr, n_method = len(attrs), len(methods)
    head_h = 0.44 if stereotype else 0.34
    body_h = 0.12 + LINE_H * (n_attr + n_method) + (LINE_H if (n_attr and n_method) else 0)
    h = head_h + body_h
    x0, y0 = cx - w / 2.0, y_top - h

    ax.add_patch(Rectangle((x0, y0), w, h, facecolor=BG_BOX, edgecolor=INK,
                           linewidth=1.2, zorder=2))
    ax.add_patch(Rectangle((x0, y_top - head_h), w, head_h, facecolor=BG_HEAD,
                           edgecolor=INK, linewidth=1.2, zorder=3))
    if stereotype:
        ax.text(cx, y_top - 0.13, stereotype, ha="center", va="center",
                fontsize=item_size - 1.2, style="italic", color=SOFT, zorder=4)
        ax.text(cx, y_top - 0.31, title, ha="center", va="center",
                fontsize=title_size, fontweight="bold", color=INK, zorder=4)
    else:
        ax.text(cx, y_top - head_h / 2.0, title, ha="center", va="center",
                fontsize=title_size, fontweight="bold", color=INK, zorder=4)

    y = y_top - head_h - 0.17
    for a in attrs:
        ax.text(x0 + 0.10, y, a, ha="left", va="center", fontsize=item_size,
                family="DejaVu Sans Mono", color="#202020", zorder=4)
        y -= LINE_H
    if n_attr and n_method:
        sep_y = y + LINE_H / 2.0
        ax.plot([x0, x0 + w], [sep_y, sep_y], color=INK, linewidth=1.0, zorder=3)
        y -= LINE_H / 2.0 + 0.01
    for m in methods:
        ax.text(x0 + 0.10, y, m, ha="left", va="center", fontsize=item_size,
                family="DejaVu Sans Mono", color="#202020", zorder=4)
        y -= LINE_H

    return {"cx": cx, "top": y_top, "bottom": y0, "left": x0, "right": x0 + w,
            "w": w, "h": h}


def _arrow(ax, points, dashed=False, color=LINE, lw=1.2):
    """Ломаная стрелка: список точек, стрелка на последнем звене."""
    for i in range(len(points) - 2):
        ax.plot([points[i][0], points[i + 1][0]], [points[i][1], points[i + 1][1]],
                color=color, linewidth=lw, linestyle="--" if dashed else "-", zorder=1)
    ax.add_patch(FancyArrowPatch(points[-2], points[-1], arrowstyle="-|>",
                                 mutation_scale=13, linestyle="--" if dashed else "-",
                                 color=color, linewidth=lw, zorder=1,
                                 shrinkA=0, shrinkB=1))


def _line(ax, p1, p2, color=LINE, lw=1.2, dashed=False):
    ax.plot([p1[0], p2[0]], [p1[1], p2[1]], color=color, linewidth=lw,
            linestyle="--" if dashed else "-", zorder=1)


def _hollow_triangle(ax, tip, direction, size=0.17):
    dx, dy = direction
    norm = (dx ** 2 + dy ** 2) ** 0.5
    dx, dy = dx / norm, dy / norm
    px, py = -dy, dx
    base_x, base_y = tip[0] - dx * size, tip[1] - dy * size
    tri = Polygon([tip,
                   (base_x + px * size * 0.6, base_y + py * size * 0.6),
                   (base_x - px * size * 0.6, base_y - py * size * 0.6)],
                  closed=True, facecolor="white", edgecolor=LINE,
                  linewidth=1.2, zorder=2)
    ax.add_patch(tri)


def _diamond(ax, at, direction, size=0.24):
    dx, dy = direction
    norm = (dx ** 2 + dy ** 2) ** 0.5
    dx, dy = dx / norm, dy / norm
    px, py = -dy, dx
    pts = [(at[0] + dx * size, at[1] + dy * size),
           (at[0] + px * size * 0.5, at[1] + py * size * 0.5),
           (at[0] - dx * size, at[1] - dy * size),
           (at[0] - px * size * 0.5, at[1] - py * size * 0.5)]
    ax.add_patch(Polygon(pts, closed=True, facecolor="white", edgecolor=LINE,
                         linewidth=1.2, zorder=2))


def _label(ax, x, y, text, size=8.2, ha="center", va="center", rotation=0):
    ax.text(x, y, text, ha=ha, va=va, fontsize=size, color=SOFT, rotation=rotation,
            zorder=5, bbox=dict(facecolor="white", edgecolor="none", pad=0.8))


def build_class_diagram(path):
    """Схема классов автоматизированной системы «Бассейн ПолесГУ»."""
    fig, ax = plt.subplots(figsize=(16.6, 13.6), dpi=170)
    ax.set_xlim(0, 16.6)
    ax.set_ylim(0, 13.6)
    ax.axis("off")

    ax.text(8.3, 13.32, "Схема классов автоматизированной системы «Бассейн ПолесГУ»",
            ha="center", va="center", fontsize=14, fontweight="bold", color=INK)

    # ---------- пунктирная область «Доменные классы» ----------
    ax.add_patch(Rectangle((0.35, 3.30), 9.65, 9.55, facecolor="none",
                           edgecolor=SOFT, linewidth=1.1, linestyle="--", zorder=0))
    ax.text(5.17, 3.52, "Доменные классы", ha="center", va="center",
            fontsize=10, style="italic", color=SOFT, zorder=5,
            bbox=dict(facecolor="white", edgecolor="none", pad=0.5))

    # ---------- иерархия клиентов ----------
    b_client = _box(
        ax, 2.7, 12.55, 3.2, "Client", "«абстрактный»",
        attrs=["- _fullName: string", "- _category: string",
               "+ FullName: string", "+ Category: string"],
        methods=["+ Client(fullName, category)", "+ virtual GetDiscount(): decimal",
                 "+ override ToString(): string"])

    b_student = _box(ax, 1.4, 9.55, 2.3, "StudentClient", None,
                     attrs=["+ CategoryName (const)"],
                     methods=["+ StudentClient(fullName)",
                              "+ override GetDiscount()"])
    b_staff = _box(ax, 4.0, 9.55, 2.3, "StaffClient", None,
                   attrs=["+ CategoryName (const)"],
                   methods=["+ StaffClient(fullName)",
                            "+ override GetDiscount()"])
    b_external = _box(ax, 6.8, 9.55, 2.5, "ExternalClient", None,
                      attrs=["+ CategoryName (const)"],
                      methods=["+ ExternalClient(fullName)",
                               "+ override GetDiscount()"])

    # линии наследования: дети -> шина -> родитель (полый треугольник у Client)
    bus_y = b_client["bottom"] - 0.45
    _line(ax, (1.4, b_student["top"]), (1.4, bus_y))
    _line(ax, (4.0, b_staff["top"]), (4.0, bus_y))
    _line(ax, (6.8, b_external["top"]), (6.8, bus_y))
    _line(ax, (1.4, bus_y), (6.8, bus_y))
    _line(ax, (2.7, bus_y), (2.7, b_client["bottom"] - 0.17))
    _hollow_triangle(ax, (2.7, b_client["bottom"]), (0, 1))

    # ---------- услуги, продажи, расходы ----------
    b_service = _box(ax, 2.2, 7.25, 3.0, "Service", None,
                     attrs=["+ Name: string", "+ ServiceType: string",
                            "+ BasePrice: decimal"],
                     methods=["+ Service(name, type, price)",
                              "+ override ToString()"])
    b_sale = _box(ax, 7.0, 7.05, 3.6, "Sale", None,
                  attrs=["+ Date: DateTime", "+ ClientFullName: string",
                         "+ ClientCategory: string", "+ ServiceName: string",
                         "+ BasePrice: decimal", "+ DiscountRate: decimal",
                         "+ FinalPrice: decimal"],
                  methods=["+ Sale(client, service, date)",
                           "+ override ToString()"])
    b_expense = _box(ax, 2.2, 5.10, 3.0, "Expense", None,
                     attrs=["+ Purpose: string", "+ Amount: decimal",
                            "+ Date: DateTime"],
                     methods=["+ Expense(purpose, amount, date)",
                              "+ override ToString()"])

    # Sale --> Service (зависимость)
    _arrow(ax, [(b_sale["left"], 5.85), (b_service["right"], 5.85)], dashed=True)
    _label(ax, 4.45, 6.08, "использует")

    # Sale --> Client (зависимость, полиморфный вызов)
    _arrow(ax, [(b_sale["right"], 6.55), (9.75, 6.55), (9.75, 10.95),
                (b_client["right"], 10.95)], dashed=True)
    _label(ax, 10.02, 8.75, "полиморфный вызов\nGetDiscount()", rotation=90)

    # ---------- правая колонка: инфраструктура ----------
    b_appdata = _box(ax, 13.4, 12.55, 3.9, "AppData", None,
                     attrs=["+ Clients: List<Client>", "+ Services: List<Service>",
                            "+ Sales: List<Sale>", "+ Expenses: List<Expense>"],
                     methods=[])
    b_manager = _box(ax, 13.4, 10.85, 3.9, "DataManager", "«статический»",
                     attrs=["- _data: AppData", "- _currentPath: string"],
                     methods=["+ Initialize()   + Load(path)",
                              "+ Save()   + SaveTo(path)",
                              "+ CreateNewFile()   + DeleteFile()"])
    b_calc = _box(ax, 13.4, 8.58, 3.9, "FinancialCalculator", "«статический»",
                  attrs=[],
                  methods=["+ CalculateRevenue(sales)",
                           "+ CalculateExpenses(expenses)",
                           "+ CalculateProfit(revenue, expenses)",
                           "+ CalculateProfitability(profit, expenses)",
                           "+ CalculateAverageCheck(revenue, count)",
                           "+ CalculateTotalDiscounts(sales)",
                           "+ CalculateSalesCount(sales)",
                           "+ FindTopService(sales)"])
    b_query = _box(ax, 13.4, 5.84, 3.9, "DataQuery", "«статический»",
                   attrs=[],
                   methods=["+ SearchClients(...)  SortClientsBy...",
                            "+ SearchServices(...)  SortServicesBy...",
                            "+ SearchSales(...)  SortSalesBy...",
                            "+ SearchExpenses(...)  SortExpensesBy...",
                            "+ FilterSalesByPeriod(...)"])
    b_builder = _box(ax, 13.4, 3.80, 3.9, "TextReportBuilder", "«статический»",
                     attrs=[],
                     methods=["+ BuildEconomicReport(...)",
                              "+ BuildSalesJournal(...)",
                              "+ BuildExpensesList(...)"])
    b_conv = _box(ax, 13.4, 2.23, 3.9, "ClientJsonConverter", None,
                  attrs=[],
                  methods=["+ Read(ref reader, ...): Client",
                           "+ Write(writer, value, ...)"])
    b_ex = _box(ax, 13.4, 1.00, 3.9, "PoolDataException", None,
                attrs=[],
                methods=["+ PoolDataException(message, inner)"])

    # агрегация AppData -> доменные списки
    _line(ax, (b_appdata["left"], 11.95), (b_client["right"], 11.95))
    _diamond(ax, (b_appdata["left"] - 0.32, 11.95), (1, 0))
    _label(ax, 7.6, 12.18, "агрегирует списки объектов")

    # DataManager -> AppData
    _arrow(ax, [(13.4, b_manager["top"]), (13.4, b_appdata["bottom"])], dashed=True)
    _label(ax, 13.7, 11.0, "использует", ha="left")

    # DataManager -> ClientJsonConverter (обход справа)
    _arrow(ax, [(b_manager["right"], 9.6), (16.1, 9.6), (16.1, 1.75),
                (b_conv["right"], 1.75)], dashed=True)
    _label(ax, 16.32, 5.6, "сериализация\nклиентов", rotation=90)

    # TextReportBuilder -> DataQuery -> FinancialCalculator
    _arrow(ax, [(13.4, b_builder["top"]), (13.4, b_query["bottom"])], dashed=True)
    _arrow(ax, [(13.4, b_query["top"]), (13.4, b_calc["bottom"])], dashed=True)

    # FinancialCalculator -> Sale (расчет показателей)
    _arrow(ax, [(b_calc["left"], 7.3), (10.55, 7.3), (10.55, 5.35),
                (b_sale["right"], 5.35)], dashed=True)
    _label(ax, 10.95, 7.62, "расчет\nпоказателей", ha="right")

    # DataQuery -> Sale (поиск/сортировка)
    _arrow(ax, [(b_query["left"], 5.0), (b_sale["right"], 5.0)], dashed=True)
    _label(ax, 10.15, 5.24, "фильтрует и сортирует")

    # ---------- формы (низ слева) ----------
    b_forms = _box(ax, 3.4, 2.85, 5.4, "Forms (View)", None,
                   attrs=["LoginForm, MainForm, ClientsForm,",
                          "ServicesForm, SalesForm, ExpensesForm,",
                          "ReportsForm"],
                   methods=["обращаются к DataManager и Analytics"])
    ax.text(3.4, 1.05, "формы используют DataManager (данные) и классы Analytics\n"
                       "(поиск, сортировка, отчеты) — обращение к файлу выполняется\n"
                       "только через DataManager",
            ha="center", va="center", fontsize=8.6, color=SOFT, style="italic")

    fig.savefig(path, bbox_inches="tight", facecolor="white")
    plt.close(fig)


def build_interaction_diagram(path):
    """Диаграмма взаимодействия пользователя, окон и менеджера данных."""
    fig, ax = plt.subplots(figsize=(15.5, 9.2), dpi=170)
    ax.set_xlim(0, 15.9)
    ax.set_ylim(0, 9.2)
    ax.axis("off")

    ax.text(7.95, 8.95, "Диаграмма взаимодействия (основной сценарий работы)",
            ha="center", va="center", fontsize=13.5, fontweight="bold", color=INK)

    actors = [
        (1.35, "Пользователь", 1.9),
        (4.0, "LoginForm", 2.0),
        (6.6, "MainForm", 2.0),
        (9.35, "Модульные окна\n(ClientsForm, SalesForm,\nReportsForm и др.)", 3.1),
        (12.35, "DataManager", 2.2),
        (14.9, "Файл данных\npool_data.json", 2.2),
    ]
    head_y = 8.35
    for x, name, w in actors:
        h = 0.62 if "\n" not in name else 0.86
        ax.add_patch(Rectangle((x - w / 2.0, head_y - h + 0.2), w, h,
                               facecolor=BG_HEAD, edgecolor=INK, linewidth=1.1, zorder=3))
        ax.text(x, head_y - h / 2.0 + 0.2, name, ha="center", va="center",
                fontsize=9.2, fontweight="bold", color=INK, zorder=4)
        ax.plot([x, x], [head_y - h + 0.2, 0.35], color=SOFT, linewidth=1.0,
                linestyle=":", zorder=1)

    msgs = [
        (1.35, 4.0, "запуск приложения", 7.55, False),
        (4.0, 6.6, "выбор роли → new MainForm(role)", 6.9, False),
        (6.6, 12.35, "Initialize(): загрузка файла данных", 6.25, False),
        (12.35, 14.9, "чтение JSON", 5.65, False),
        (14.9, 12.35, "списки данных", 5.1, True),
        (6.6, 9.35, "открыть модуль (меню / кнопки)", 4.45, False),
        (9.35, 12.35, "добавить / изменить / найти / отсортировать", 3.85, False),
        (12.35, 14.9, "Save(): запись файла", 3.25, False),
        (9.35, 12.35, "BuildEconomicReport() / BuildSalesJournal()", 2.65, False),
        (12.35, 14.9, "запись отчета в .txt", 2.05, False),
        (9.35, 1.35, "результат: таблица, отчет, сообщения", 1.0, True),
    ]
    for x1, x2, label, y, dashed in msgs:
        _arrow(ax, [(x1, y), (x2, y)], dashed=dashed)
        mid = (x1 + x2) / 2.0
        ax.text(mid, y + 0.17, label, ha="center", va="center", fontsize=8.6,
                color="#202020", zorder=4,
                bbox=dict(facecolor="white", edgecolor="none", pad=0.6))

    fig.savefig(path, bbox_inches="tight", facecolor="white")
    plt.close(fig)


def build_menu_diagram(path):
    """Структура меню главного окна."""
    fig, ax = plt.subplots(figsize=(14.5, 9.0), dpi=170)
    ax.set_xlim(0, 14.5)
    ax.set_ylim(0, 9.0)
    ax.axis("off")

    ax.text(7.25, 8.72, "Структура меню главного окна (MainForm)",
            ha="center", va="center", fontsize=13.5, fontweight="bold", color=INK)

    def node(x, y, w, text, head=False, admin=False, h=0.44):
        face = INK if head else ("#FDF3D8" if admin else "#FFFFFF")
        color = "white" if head else "#202020"
        ax.add_patch(Rectangle((x - w / 2.0, y - h / 2.0), w, h, facecolor=face,
                               edgecolor=INK, linewidth=1.1, zorder=3))
        ax.text(x, y, text + ("  *" if admin else ""), ha="center", va="center",
                fontsize=9.3, fontweight="bold" if head else "normal",
                color=color, zorder=4)
        return y - h / 2.0

    root_bottom = node(7.25, 8.0, 3.4, "MainForm (меню)", head=True, h=0.5)

    branches = [
        (1.6, "Файл", [
            ("Создать файл данных...", False),
            ("Открыть файл данных...", False),
            ("Сохранить данные (Ctrl+S)", False),
            ("Удалить файл данных...", True),
            ("Создать резервную копию...", True),
            ("Восстановить из копии...", True),
            ("Сменить пользователя", False),
            ("Выход", False),
        ]),
        (4.45, "Справочники", [
            ("Клиенты...", False),
            ("Услуги...", False),
        ]),
        (7.25, "Операции", [
            ("Продажи...", False),
            ("Расходы...", True),
            ("Абонементы...", False),
            ("Расписание секций...", False),
        ]),
        (10.35, "Отчёты", [
            ("Экономические показатели...", True),
            ("Статистика и диаграммы...", True),
        ]),
        (13.0, "Справка", [
            ("О программе", False),
        ]),
    ]

    mid_y = 6.85
    for bx, bname, items in branches:
        node(bx, mid_y, 2.3 if len(bname) < 10 else 2.6, bname)
        _line(ax, (7.25, root_bottom), (bx, mid_y + 0.24))
        trunk_top = mid_y - 0.24
        y = mid_y - 0.85
        rows = []
        for item, admin in items:
            w = max(2.0, 0.088 * len(item) + 0.6)
            rows.append((y, w, item, admin))
            y -= 0.62
        y_last = rows[-1][0]
        _line(ax, (bx, trunk_top), (bx, y_last + 0.2))
        for y_item, w, txt, admin in rows:
            node(bx, y_item, w, txt, admin=admin, h=0.40)
            _line(ax, (bx, y_item + 0.2), (bx - w / 2.0, y_item + 0.2))

    ax.text(0.45, 0.45, "* — пункт доступен только роли «Администратор»",
            ha="left", va="center", fontsize=9, style="italic", color=SOFT)

    fig.savefig(path, bbox_inches="tight", facecolor="white")
    plt.close(fig)


def build_extension_diagram(path):
    """Схема дополнительных модулей: абонементы, расписание, статистика."""
    fig, ax = plt.subplots(figsize=(14.6, 10.8), dpi=170)
    ax.set_xlim(0, 14.6)
    ax.set_ylim(0, 10.8)
    ax.axis("off")

    ax.text(7.3, 10.52, "Схема дополнительных модулей (абонементы, расписание, статистика)",
            ha="center", va="center", fontsize=13.5, fontweight="bold", color=INK)

    # ---------- зоны ----------
    zones = [
        (0.35, 3.02, 4.30, 7.08, "Классы новых сущностей (Models)"),
        (4.95, 3.30, 5.00, 6.80, "Хранилища и сервисы (Data, Analytics)"),
        (10.25, 3.30, 4.00, 6.80, "Новые окна интерфейса (Forms)"),
    ]
    for x, y, w, h, name in zones:
        ax.add_patch(Rectangle((x, y), w, h, facecolor="none", edgecolor=SOFT,
                               linewidth=1.1, linestyle="--", zorder=0))
        ax.text(x + w / 2.0, y + 0.20, name, ha="center", va="center",
                fontsize=9.6, style="italic", color=SOFT, zorder=5)

    # ---------- Models ----------
    g_card = _box(ax, 2.5, 9.95, 3.9, "SubscriptionCard", attrs=(
        "+ ClientFullName: string",
        "+ VisitsTotal / VisitsUsed: int",
        "+ ValidUntil: DateTime",
        "+ Cost: decimal",
    ), methods=(
        "+ UseVisit(): void",
        "+ StatusText: string",
        "+ RemainingVisits: int",
    ))
    g_session = _box(ax, 2.5, g_card["bottom"] - 0.24, 3.9, "TrainingSession", attrs=(
        "+ Coach: string",
        "+ DayOfWeek, StartTime",
        "+ Capacity / Price",
        "+ Enrollments: List<Enrollment>",
    ), methods=(
        "+ IsFull: bool",
        "+ SeatsText: string",
        "+ ScheduleText: string",
    ))
    g_enroll = _box(ax, 2.5, g_session["bottom"] - 0.24, 3.9, "Enrollment", attrs=(
        "+ SessionId: int",
        "+ ClientFullName: string",
    ), methods=(
        "+ EnrolledAt: DateTime",
    ))

    # ---------- Data / Analytics ----------
    g_sub_store = _box(ax, 6.2, 9.95, 2.35, "SubscriptionStore", stereotype="«статический»", methods=(
        "+ Add(...)",
        "+ UseVisit(id)",
        "+ Search(...)",
        "+ SortBy...(...)",
    ))
    g_sched_store = _box(ax, 6.2, g_sub_store["bottom"] - 0.25, 2.35, "ScheduleStore",
                         stereotype="«статический»", methods=(
        "+ AddSession(...)",
        "+ Enroll(...)",
        "+ CancelEnrollment(...)",
        "+ Search(...)",
    ))
    g_backup = _box(ax, 6.2, g_sched_store["bottom"] - 0.25, 2.35, "BackupManager",
                    stereotype="«статический»", methods=(
        "+ CreateBackup(reason)",
        "+ Restore(path)",
        "+ ListBackups()",
    ))
    g_audit = _box(ax, 8.65, 9.95, 2.35, "AuditLogger", stereotype="«статический»", methods=(
        "+ Log(action, details)",
        "+ CurrentUser",
    ))
    g_chart = _box(ax, 8.65, g_audit["bottom"] - 0.25, 2.35, "ChartRenderer",
                   stereotype="«статический»", methods=(
        "+ DrawBarChart(...)",
        "+ DrawPieChart(...)",
    ))
    g_csv = _box(ax, 8.65, g_chart["bottom"] - 0.25, 2.35, "CsvExporter",
                 stereotype="«статический»", methods=(
        "+ Export(path, ...)",
    ))

    # наследование панели диаграмм от Panel
    ax.add_patch(Rectangle((8.65 - 1.05, 5.25), 2.10, 0.40, facecolor=BG_BOX,
                           edgecolor=INK, linewidth=1.1, zorder=2))
    ax.text(8.65, 5.45, "DoubleBufferedPanel", ha="center", va="center",
            fontsize=8.6, fontweight="bold", color=INK, zorder=4)
    _line(ax, (8.65, 5.65), (8.65, 5.95))
    _hollow_triangle(ax, (8.65, 5.95), (0, 1))
    ax.add_patch(Rectangle((8.65 - 1.05, 5.95), 2.10, 0.40, facecolor="none",
                           edgecolor=SOFT, linewidth=1.1, linestyle="--", zorder=2))
    ax.text(8.65, 6.15, "Panel (Windows Forms)", ha="center", va="center",
            fontsize=8.6, color=SOFT, zorder=4)
    _label(ax, 9.84, 5.45, "наследование", size=7.2, rotation=90)

    # папка резервных копий
    ax.add_patch(Rectangle((6.2 - 1.05, 4.05), 2.10, 0.42, facecolor="#FDF3D8",
                           edgecolor=INK, linewidth=1.1, zorder=2))
    ax.text(6.2, 4.26, "папка backups/", ha="center", va="center",
            fontsize=8.6, color="#202020", zorder=4)
    _arrow(ax, [(6.2, g_backup["bottom"]), (6.2, 4.47)], dashed=True)
    _label(ax, 7.42, 4.85, "копирует\nфайлы данных", size=7.6)

    # ---------- Forms ----------
    def form_box(cx, y_top, w, h, title, subtitle):
        ax.add_patch(Rectangle((cx - w / 2.0, y_top - h), w, h, facecolor=BG_BOX,
                               edgecolor=INK, linewidth=1.2, zorder=2))
        ax.text(cx, y_top - 0.30, title, ha="center", va="center",
                fontsize=9.8, fontweight="bold", color=INK, zorder=4)
        ax.text(cx, y_top - 0.62, subtitle, ha="center", va="center",
                fontsize=8.4, color="#202020", zorder=4)
        return y_top - h

    b1 = form_box(12.25, 9.95, 3.5, 0.95, "SubscriptionCardsForm",
                  "абонементы и контроль посещений")
    b2 = form_box(12.25, b1 - 0.25, 3.5, 0.95, "ScheduleForm",
                  "расписание секций и запись")
    b3 = form_box(12.25, b2 - 0.25, 3.5, 0.95, "StatisticsForm",
                  "показатели и диаграммы (GDI+)")
    form_box(12.25, b3 - 0.25, 3.5, 0.95, "MainForm (базовое окно)",
             "меню и кнопки перехода к модулям")

    # ---------- связи «окна — хранилища» (через коридоры между зонами) ----------
    _arrow(ax, [(10.45, 9.30), (10.14, 9.30), (10.14, 8.70), (7.42, 8.70)],
           dashed=True, color=SOFT)
    _label(ax, 10.20, 9.00, "использует", size=7.2, rotation=90)

    _arrow(ax, [(10.45, 8.25), (10.14, 8.25), (10.14, 7.52), (7.42, 7.52)],
           dashed=True, color=SOFT)
    _label(ax, 10.20, 7.90, "использует", size=7.2, rotation=90)

    _arrow(ax, [(10.45, 6.95), (9.98, 6.95)], dashed=True, color=SOFT)

    # журнал действий из главного окна
    _arrow(ax, [(12.25, 5.40), (12.25, 5.10), (10.06, 5.10), (10.06, 9.40), (9.87, 9.40)],
           dashed=True, color=SOFT)
    _label(ax, 10.06, 6.10, "журналирует\nоперации", size=7.2, rotation=90)

    # ---------- связи «хранилища — модели» ----------
    _arrow(ax, [(5.02, 9.20), (4.50, 9.05)], color=LINE)
    _label(ax, 4.78, 9.45, "хранит", size=7.6)

    _arrow(ax, [(5.02, 7.55), (4.50, 6.85)], color=LINE)
    _label(ax, 4.84, 7.45, "хранит", size=7.6)

    _arrow(ax, [(5.02, 6.95), (4.78, 6.95), (4.78, 4.60), (4.50, 4.60)], color=LINE)
    _label(ax, 4.90, 5.80, "хранит записи", size=7.4, rotation=90)

    ax.text(7.3, 2.85,
            "Новые хранилища работают со своими файлами (subscriptions.json, schedule_data.json) "
            "и не изменяют базовый класс AppData; окно StatisticsForm использует также \n"
            "ChartRenderer, CsvExporter, DataQuery и FinancialCalculator базового проекта",
            ha="center", va="center", fontsize=8.4, style="italic", color=SOFT)

    fig.savefig(path, bbox_inches="tight", facecolor="white")
    plt.close(fig)


def build_all():
    _ensure_dir()
    paths = {
        "class": os.path.join(OUT_DIR, "class_diagram.png"),
        "interaction": os.path.join(OUT_DIR, "interaction_diagram.png"),
        "menu": os.path.join(OUT_DIR, "menu_diagram.png"),
        "extension": os.path.join(OUT_DIR, "extension_diagram.png"),
    }
    build_class_diagram(paths["class"])
    build_interaction_diagram(paths["interaction"])
    build_menu_diagram(paths["menu"])
    build_extension_diagram(paths["extension"])
    return paths


if __name__ == "__main__":
    for name, p in build_all().items():
        print(name, p, os.path.getsize(p))
