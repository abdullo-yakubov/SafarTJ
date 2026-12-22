# Техническое задание

# Проект: SafarTJ — цифровая туристическая платформа Таджикистана

Версия документа: 1.0
Дата: 30.06.2026
Статус: Черновик для разработки MVP

---

## Оглавление

1. Общая информация о проекте
2. Технологический стек
3. Архитектура системы
4. Роли пользователей и права доступа
5. Функциональные модули
6. База данных PostgreSQL — полная схема
7. REST API — спецификация эндпоинтов
8. Frontend (React) — детальная структура
9. Админ-панель (Blazor WebAssembly) — детальная структура
10. Нефункциональные требования
11. Интеграции с внешними сервисами
12. Этапы разработки (Roadmap)
13. Критерии приёмки (Definition of Done)
14. Глоссарий

---

## 1. Общая информация о проекте

### 1.1 Название проекта

**SafarTJ** (от тадж./перс. «сафар» — путешествие). Рабочее название, может быть заменено на этапе брендинга. Домен-кандидат: `safartj.com` / `safar.tj`.

### 1.2 Цель и концепция

Создать единую цифровую платформу (веб-сайт + админ-панель, с прицелом на мобильное приложение во второй фазе), которая закрывает три ключевые проблемы иностранного туриста в Таджикистане:

1. Поиск и бронирование размещения (гостевые дома, хостелы, юрточные стоянки, гиды-водители) онлайн, в реальном времени, без переписки в мессенджерах.
2. Навигация и планирование маршрутов в условиях слабой связи (Памирский тракт, Фанские горы, Ваханская долина) — офлайн-карты, точки интереса, статус дорог и перевалов.
3. Бюрократическая подготовка к поездке — информация о визах и оформление GBAO-пермита (разрешение на въезд в Горно-Бадахшанскую автономную область) через единый интерфейс.

### 1.3 Целевая аудитория

| Сегмент | Описание | Доля от текущего потока | Приоритет для платформы |
|---|---|---|---|
| Independent/backpacker туристы | Самостоятельные путешественники из Европы, США, Китая, Кореи | низкая (десятки тысяч/год), но растёт быстрее всего | Высокий — основная ЦА MVP |
| Региональные туристы (СНГ) | Узбекистан, Россия, Киргизия, Казахстан | ~90% потока | Средний — другие паттерны поведения (часто организованные туры, короткие поездки) |
| Организованные группы | Через туроператоров (Pamir Guides, Advantour и т.п.) | малая доля от общего числа | Низкий на MVP, но партнёрская интеграция как B2B-канал в фазе 2 |
| Локальные партнёры (поставщики) | Владельцы гостевых домов, гиды, водители, юрточные стоянки | — | Высокий — вторая сторона маркетплейса |

### 1.4 Ключевая проблема и решение

Существующие туроператоры работают по модели «напишите нам в WhatsApp», без бронирования в реальном времени, без агрегации предложений, без публичных цен. SafarTJ решает это как двусторонний маркетплейс (turist ↔ partner) с прозрачным ценообразованием, мгновенным бронированием и пользовательским контентом (отзывы, фото, треки маршрутов).

### 1.5 Уникальное торговое предложение (УТП)

- Единственная платформа, объединяющая размещение + гидов/транспорт + маршруты + GBAO-пермит в одном месте.
- Офлайн-карты и точки интереса, работающие без интернета (критично для Памирского тракта).
- Прозрачные цены и мгновенное бронирование вместо переписки с турагентствами.
- Контент от реальных путешественников (отзывы, фото, GPS-треки), а не маркетинговые тексты турагентств.

### 1.6 География покрытия (поэтапно)

- **Фаза 1 (MVP):** Душанбе, Памирский тракт (Хорог, Мургаб, Ишкашим), Ваханская долина, Фанские горы (Искандеркуль, Семь озёр), Пенджикент, Худжанд.
- **Фаза 2:** расширение на южные регионы (Куляб, Бохтар), горнолыжные и эко-маршруты.
- **Фаза 3:** интеграция приграничных маршрутов (Кыргызстан — Памирский тракт Ош–Хорог, Узбекистан — Шёлковый путь).

### 1.7 Бизнес-модель / монетизация

| Источник дохода | Механизм | Этап |
|---|---|---|
| Комиссия с бронирований | 10–15% с партнёра за каждое подтверждённое бронирование размещения/тура | MVP |
| Комиссия с GBAO-пермита | Фиксированная сервисная плата за оформление через платформу | Фаза 2 |
| Платное продвижение партнёров | Поднятие объявления в выдаче, выделение бейджем «Рекомендуем» | Фаза 2 |
| Партнёрские интеграции (страхование, SIM-карты, трансферы из аэропорта) | Реферальная комиссия | Фаза 3 |
| B2B-доступ для туроператоров | API/панель для оптовой загрузки бронирований | Фаза 3 |


---

## 2. Технологический стек

### 2.1 Backend

- **Язык / платформа:** C# 12, .NET 8 (LTS).
- **Веб-фреймворк:** ASP.NET Core Web API.
- **Архитектура:** Clean Architecture (Domain / Application / Infrastructure / API), CQRS через MediatR.
- **ORM:** Entity Framework Core 8 (Code-First, миграции).
- **Валидация:** FluentValidation.
- **Маппинг:** AutoMapper или Mapster.
- **Аутентификация:** ASP.NET Core Identity + JWT (access + refresh tokens).
- **Логирование:** Serilog (sink в файл + PostgreSQL/Seq).
- **Фоновые задачи:** Hangfire (напоминания о бронировании, очистка просроченных токенов, рассылки).
- **Кэширование:** Redis (кэш каталога, сессии, rate limiting).
- **Документация API:** Swagger / OpenAPI 3.0 (Swashbuckle).
- **Тестирование:** xUnit, Moq, FluentAssertions, Testcontainers (для интеграционных тестов с реальным PostgreSQL в Docker).

### 2.2 База данных

- **СУБД:** PostgreSQL 16.
- **Расширения:** PostGIS (геоданные точек интереса, маршрутов, расчёт расстояний), pg_trgm (полнотекстовый/нечёткий поиск).
- **Миграции:** EF Core Migrations.
- **Резервное копирование:** ежедневный `pg_dump` + WAL-архивирование для point-in-time recovery.

### 2.3 Frontend (клиентское приложение, пользовательская часть)

- **Язык:** JavaScript (ES2022+), без TypeScript на старте (опционально миграция в фазе 2).
- **Фреймворк:** React 18.
- **Сборщик:** Vite.
- **Роутинг:** React Router v6.
- **State management:** Redux Toolkit + RTK Query (для работы с API, кэш запросов).
- **UI-библиотека компонентов:** кастомная дизайн-система на базе Tailwind CSS (без тяжёлых UI-китов, чтобы контролировать уникальный визуальный стиль).
- **Карты:** MapLibre GL JS + векторные тайлы (офлайн-кэширование через Service Worker).
- **Формы:** React Hook Form + Zod (валидация на клиенте).
- **Интернационализация:** react-i18next (RU, EN, TJ; TJ — латиница/кириллица согласно ГОСТ Таджикистана).
- **PWA:** Service Worker + Workbox для офлайн-режима (кэш карточек маршрутов, карт, бронирований).

### 2.4 Админ-панель

- **Технология:** Blazor WebAssembly (.NET 8), хостится как статичное SPA, обращается к тому же REST API.
- **UI-кит:** MudBlazor (Material Design компоненты — таблицы, формы, графики).
- **State management:** Fluxor (Flux-паттерн для Blazor) или встроенные сервисы DI с событиями.
- **Графики/аналитика:** ApexCharts.Blazor или ChartJs.Blazor.

### 2.5 Инфраструктура и DevOps

- **Контейнеризация:** Docker, docker-compose для локальной разработки (api, db, redis, admin, frontend).
- **CI/CD:** GitHub Actions (build → test → docker build → deploy).
- **Хостинг (вариант):** VPS/Cloud (например, контур с reverse-proxy Nginx, либо облако с managed PostgreSQL).
- **Reverse proxy:** Nginx (TLS-терминация, балансировка, кэш статики).
- **Мониторинг:** Prometheus + Grafana, либо облачный APM (опционально на MVP).
- **Хранилище файлов:** S3-совместимое объектное хранилище (фото объектов размещения, документы для GBAO).

### 2.6 Сторонние сервисы и интеграции

- Платёжный шлюз: Корти Милли / Алиф Молия (локальные карты) + Stripe (иностранные карты, для туристов).
- SMS-провайдер: локальный (Tcell/Megafon Tajikistan API) для OTP-верификации тадж. партнёров.
- Email: SendGrid / Postmark (транзакционные письма).
- Карты/геокодинг: OpenStreetMap данные + Nominatim (геокодинг), MapTiler (тайлы) как fallback.


---

## 3. Архитектура системы

### 3.1 Общая схема компонентов

```
                         ┌───────────────────────┐
                         │   Пользователи (web)   │
                         │  React SPA (PWA)       │
                         └──────────┬─────────────┘
                                    │ HTTPS / REST + JSON
                                    ▼
                         ┌───────────────────────┐
                         │   Nginx (reverse proxy)│
                         └──────────┬─────────────┘
                                    │
                 ┌──────────────────┼───────────────────┐
                 ▼                                       ▼
     ┌─────────────────────┐                 ┌─────────────────────┐
     │  ASP.NET Core API    │                 │ Blazor WASM (admin) │
     │  (.NET 8)             │ ◄──────────────┤ статичный SPA-бандл │
     └──────────┬────────────┘   REST API     └─────────────────────┘
                 │
     ┌───────────┼─────────────┬───────────────┬────────────────┐
     ▼           ▼             ▼               ▼                ▼
 PostgreSQL   Redis (кэш,   Hangfire       S3-хранилище   Внешние сервисы
 + PostGIS    rate-limit)  (фоновые        (фото,         (платежи, SMS,
                            задачи)         документы)     email, карты)
```

### 3.2 Слоистая архитектура backend (Clean Architecture)

- **SafarTJ.Domain** — сущности (Entities), value objects, доменные перечисления, доменные исключения. Без зависимостей от других слоёв.
- **SafarTJ.Application** — use cases (Commands/Queries через CQRS + MediatR), DTO, интерфейсы репозиториев и сервисов, валидаторы FluentValidation, маппинг.
- **SafarTJ.Infrastructure** — реализация репозиториев (EF Core), интеграции с внешними сервисами (платежи, SMS, email, S3), миграции БД.
- **SafarTJ.API** — контроллеры (или Minimal API endpoints), middleware (аутентификация, обработка ошибок, логирование запросов), Swagger, DI-композиция.
- **SafarTJ.Tests** — модульные и интеграционные тесты по каждому слою.

Правило зависимостей: Domain ← Application ← Infrastructure/API (внешние слои зависят от внутренних, не наоборот).

### 3.3 Принципы взаимодействия Frontend ↔ API ↔ DB

- Все запросы — REST/JSON по HTTPS, версионирование API через префикс `/api/v1/...`.
- Аутентификация — Bearer JWT в заголовке `Authorization`.
- Пагинация для списков — `?page=1&pageSize=20`, ответ включает `totalCount`, `totalPages`.
- Фильтрация — query-параметры (`?city=Khorog&priceMin=10&priceMax=50&amenities=wifi,parking`).
- Формат ошибок — единый объект `ProblemDetails` (RFC 7807): `{ type, title, status, detail, errors: { field: [messages] } }`.
- Идемпотентность платёжных операций — заголовок `Idempotency-Key` для запросов создания платежа/бронирования.

### 3.4 Аутентификация и авторизация

- Регистрация/вход: email + пароль, а также OAuth (Google) для туристов — упрощает онбординг иностранцев.
- JWT access token — время жизни 15 минут; refresh token — 30 дней, хранится в httpOnly cookie, ротация при каждом обновлении.
- Роли хранятся в claims токена (`role: Tourist | Partner | Moderator | Admin`).
- Авторизация на уровне API — атрибуты `[Authorize(Roles = "...")]` + policy-based для более гранулярных правил (например, «партнёр может редактировать только свои объекты» — через resource-based authorization handler).
- Двухфакторная защита (OTP по SMS) — обязательна при регистрации партнёра (владельца жилья/гида), опциональна для туриста.


---

## 4. Роли пользователей и права доступа

### 4.1 Перечень ролей

| Роль | Код | Описание |
|---|---|---|
| Гость | `Guest` | Неавторизованный посетитель сайта |
| Турист | `Tourist` | Зарегистрированный пользователь, бронирует размещение/туры |
| Партнёр | `Partner` | Владелец гостевого дома, гид или водитель — размещает предложения |
| Модератор | `Moderator` | Проверяет и публикует объявления партнёров, модерирует отзывы |
| Администратор | `Admin` | Полный доступ, управление пользователями, финансами, настройками системы |

### 4.2 Матрица прав доступа

| Действие | Guest | Tourist | Partner | Moderator | Admin |
|---|:---:|:---:|:---:|:---:|:---:|
| Просмотр каталога объектов | ✔ | ✔ | ✔ | ✔ | ✔ |
| Просмотр карты и маршрутов | ✔ | ✔ | ✔ | ✔ | ✔ |
| Регистрация / вход | ✔ | — | — | — | — |
| Бронирование объекта | ✘ | ✔ | ✘ | ✘ | ✔ |
| Оставить отзыв (после поездки) | ✘ | ✔ | ✘ | ✘ | ✘ |
| Создание объявления (жильё/тур) | ✘ | ✘ | ✔ (своё) | ✔ | ✔ |
| Редактирование своего объявления | ✘ | ✘ | ✔ (своё) | ✔ | ✔ |
| Подтверждение/публикация объявления | ✘ | ✘ | ✘ | ✔ | ✔ |
| Модерация отзывов | ✘ | ✘ | ✘ | ✔ | ✔ |
| Управление пользователями (бан, роли) | ✘ | ✘ | ✘ | ✘ | ✔ |
| Доступ к финансовой отчётности | ✘ | ✘ | ✔ (своя) | ✘ | ✔ |
| Настройки системы (тарифы, комиссии) | ✘ | ✘ | ✘ | ✘ | ✔ |
| Подача заявки на GBAO-пермит | ✘ | ✔ | ✘ | ✘ | ✔ |
| Просмотр audit log | ✘ | ✘ | ✘ | ✘ | ✔ |


---

## 5. Функциональные модули

### 5.1 Регистрация и аутентификация

**Пользовательские сценарии:**
- Турист регистрируется по email + паролю или через Google OAuth.
- Партнёр регистрируется по email/телефону, проходит верификацию SMS-кодом (OTP, 6 цифр, срок действия 5 минут, не более 5 попыток ввода, повторная отправка не чаще раз в 60 секунд).
- Восстановление пароля по email-ссылке (токен живёт 1 час, одноразовый).
- Выход из аккаунта инвалидирует refresh token на сервере (запись в таблицу `refresh_tokens` помечается `revoked_at`).

**Бизнес-правила:**
- Email уникален в системе (case-insensitive).
- Пароль: минимум 8 символов, минимум 1 цифра, минимум 1 буква в верхнем регистре — валидируется и на клиенте (Zod), и на сервере (FluentValidation).
- После регистрации турист сразу активен; партнёр получает статус `PendingVerification` до подтверждения телефона и проверки документов модератором.

**Edge cases:**
- Повторная регистрация с уже существующим email → ошибка 409 с понятным сообщением.
- Истёкший refresh token → редирект на страницу логина с сохранением исходного URL для возврата после входа.

### 5.2 Профиль пользователя

Поля профиля туриста: имя, фамилия, фото, страна, предпочитаемый язык интерфейса, телефон (опционально), история бронирований, избранное, написанные отзывы.

Поля профиля партнёра: всё вышеуказанное + название бизнеса, тип (гостевой дом / гид / водитель / юрточный лагерь), документы для верификации (скан паспорта или патента предпринимателя), реквизиты для выплат, список объявлений, рейтинг, статистика бронирований.

### 5.3 Каталог размещения (Listings)

Карточка объекта размещения содержит: тип (гостевой дом, хостел, юрта, гостиница), название, описание (мультиязычное), адрес/координаты, фотографии (до 20 шт., минимум 3 для публикации), удобства (Wi-Fi, горячая вода, парковка, питание включено), цена за ночь, вместимость, правила (можно ли с животными, курение), календарь доступности, минимальный срок бронирования, рейтинг и количество отзывов.

**Бизнес-правила:**
- Объявление публикуется только после модерации (статус `Draft → PendingReview → Published / Rejected`).
- Партнёр управляет календарём доступности (блокировка занятых дат вручную или автоматически при подтверждённом бронировании).
- Цены указываются в сомони (TJS) и автоматически конвертируются в USD/EUR для отображения иностранному туристу по курсу НБТ (обновление курса — раз в сутки через фоновую задачу Hangfire).

### 5.4 Каталог гидов, водителей и туров

Аналогичная структура карточки: профиль гида/водителя (опыт, языки общения, фото транспорта при наличии), готовые туристические маршруты (Tour) с описанием по дням (Itinerary), включённые/невключённые услуги, цена за человека или за группу, минимальный/максимальный размер группы, доступные даты выезда.

### 5.5 Бронирование

**Сценарий бронирования размещения:**
1. Турист выбирает даты заезда/выезда и количество гостей.
2. Система проверяет доступность по календарю объекта (без блокировки на этом шаге).
3. Турист подтверждает бронирование → создаётся запись со статусом `Pending`, даты блокируются на 15 минут (soft-hold) до оплаты.
4. После успешной оплаты статус меняется на `Confirmed`, партнёр получает уведомление.
5. Если оплата не завершена за 15 минут — soft-hold снимается, бронирование переходит в `Expired`.

**Статусы бронирования:** `Pending → AwaitingPayment → Confirmed → CompletedTrip → Cancelled / Expired / Refunded`.

**Правила отмены:** бесплатная отмена за 48+ часов до заезда; при отмене позже — удержание согласно политике партнёра (Flexible / Moderate / Strict — три предустановленных тарифа отмены).

### 5.6 Платежи

- Поддержка карт Корти Милли/Алиф (для туристов из региона) и международных карт через Stripe (для туристов из дальнего зарубежья).
- Транзакция логируется в таблице `payments` со статусами `Initiated → Authorized → Captured → Refunded / Failed`.
- Комиссия платформы вычитается автоматически, партнёру начисляется чистая сумма на внутренний баланс (выплаты — раз в две недели, ручной экспорт реестра на MVP, автоматизация в фазе 2).

### 5.7 Маршруты и офлайн-карты

- Предзагруженные маршруты (Памирский тракт, Фанские горы и т.д.) с точками интереса (POI): достопримечательности, заправки, общественные туалеты, погранпосты, медпункты, места с сотовой связью.
- Возможность скачать офлайн-пакет карты (векторные тайлы региона + список POI) перед поездкой через PWA Service Worker — работает без интернета.
- Статус дорог/перевалов — модерируемый пользовательский контент («перевал открыт/закрыт», дата последнего обновления), редактируется партнёрами-гидами и подтверждается модератором.

### 5.8 GBAO-пермит и визовая информация

- Информационный блок: визовые требования по странам (статично обновляемый контент через CMS в админке).
- Форма подачи заявки на GBAO-пермит: ФИО, номер паспорта, даты поездки, маршрут, загрузка скана паспорта → заявка обрабатывается партнёром-агентом или передаётся во внешнюю систему (на MVP — полуавтоматический процесс: заявка формируется на платформе, обрабатывается вручную операционной командой, в фазе 2 — прямая интеграция с государственным сервисом при его доступности через API).

### 5.9 Отзывы и рейтинги

- Отзыв можно оставить только после статуса бронирования `CompletedTrip` (защита от фейковых отзывов).
- Рейтинг 1–5 по нескольким критериям (чистота, расположение, соответствие описанию, гостеприимство) + общий текстовый отзыв + фото.
- Модерация отзывов перед публикацией (антиспам, проверка на оскорбления — базовый фильтр по словарю + ручная проверка).
- Партнёр может ответить на отзыв публично один раз.

### 5.10 Уведомления

- Каналы: email (обязательно), push через PWA (опционально, фаза 2), SMS (только для критичных событий партнёрам — новое бронирование).
- Триггеры: подтверждение бронирования, напоминание за 48 часов до заезда, новый отзыв, статус GBAO-заявки, истечение soft-hold.

### 5.11 Поиск и фильтрация

- Полнотекстовый поиск по названию/описанию (PostgreSQL `pg_trgm` + `tsvector`).
- Фильтры: город/регион, диапазон цен, тип размещения, удобства, рейтинг, даты доступности.
- Сортировка: по цене, по рейтингу, по популярности (количество бронирований за последние 90 дней).
- Геопоиск «рядом со мной» / «рядом с точкой маршрута» (PostGIS `ST_DWithin`).

### 5.12 Избранное

Турист может добавлять объекты/туры в список избранного (таблица `favorites`), доступно только авторизованным.

### 5.13 Многоязычность

Интерфейс: русский, английский, таджикский (на MVP). Контент объявлений — мультиязычные поля (партнёр заполняет минимум на одном языке, остальные — автоперевод с пометкой «машинный перевод» и возможностью ручного редактирования).

### 5.14 Чат между туристом и партнёром

На MVP — отсутствует (заменяется структурированными полями бронирования + комментарий к бронированию, до 500 символов). Полноценный чат в реальном времени — фаза 2 (SignalR).


---

## 6. База данных PostgreSQL — полная схема

Соглашения: имена таблиц во множественном числе, `snake_case`; первичные ключи — `id UUID DEFAULT gen_random_uuid()`; во всех таблицах — `created_at TIMESTAMPTZ DEFAULT now()`, `updated_at TIMESTAMPTZ`, мягкое удаление — `deleted_at TIMESTAMPTZ NULL` (где применимо).

### 6.1 `users`

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| email | VARCHAR(256) | UNIQUE, NOT NULL |
| phone | VARCHAR(20) | NULL |
| password_hash | VARCHAR(512) | NOT NULL (пусто для OAuth-only) |
| first_name | VARCHAR(100) | NOT NULL |
| last_name | VARCHAR(100) | NULL |
| avatar_url | VARCHAR(512) | NULL |
| country_code | CHAR(2) | NULL |
| preferred_language | VARCHAR(5) | DEFAULT 'en' |
| status | VARCHAR(20) | NOT NULL, DEFAULT 'Active' (Active/Blocked/PendingVerification) |
| email_confirmed | BOOLEAN | DEFAULT false |
| phone_confirmed | BOOLEAN | DEFAULT false |
| google_id | VARCHAR(128) | NULL, UNIQUE |
| created_at | TIMESTAMPTZ | DEFAULT now() |
| updated_at | TIMESTAMPTZ | NULL |
| deleted_at | TIMESTAMPTZ | NULL |

Индексы: `UNIQUE(email)`, `INDEX(phone)`.

### 6.2 `roles` / `user_roles`

`roles(id SMALLINT PK, code VARCHAR(20) UNIQUE, name VARCHAR(50))` — статичные строки: Tourist, Partner, Moderator, Admin.
`user_roles(user_id UUID FK→users, role_id SMALLINT FK→roles, PRIMARY KEY(user_id, role_id))`.

### 6.3 `partner_profiles`

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| user_id | UUID | FK→users, UNIQUE, NOT NULL |
| business_name | VARCHAR(200) | NOT NULL |
| partner_type | VARCHAR(20) | NOT NULL (GuestHouse/Guide/Driver/YurtCamp) |
| description | TEXT | NULL |
| verification_status | VARCHAR(20) | DEFAULT 'Pending' (Pending/Verified/Rejected) |
| verification_document_url | VARCHAR(512) | NULL |
| payout_details | JSONB | NULL (номер счёта/карты, зашифровано на уровне приложения) |
| rating_avg | NUMERIC(2,1) | DEFAULT 0 |
| reviews_count | INTEGER | DEFAULT 0 |
| created_at | TIMESTAMPTZ | DEFAULT now() |

### 6.4 `regions` / `locations`

`regions(id SMALLINT PK, name_en, name_ru, name_tj VARCHAR(100))` — Дущанбе, ГБАО, Согдийская область, Хатлон, РРП.

`locations` (точки интереса, POI):

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| region_id | SMALLINT | FK→regions |
| name | VARCHAR(200) | NOT NULL |
| type | VARCHAR(30) | NOT NULL (Attraction/GasStation/Toilet/BorderPost/Medical/CellSignal/Viewpoint) |
| geom | GEOGRAPHY(Point, 4326) | NOT NULL (PostGIS) |
| description | TEXT | NULL |
| photo_url | VARCHAR(512) | NULL |
| verified | BOOLEAN | DEFAULT false |
| created_by | UUID | FK→users |

Индекс: `GIST(geom)`.

### 6.5 `routes` / `route_points`

`routes(id UUID PK, name VARCHAR(200), description TEXT, difficulty VARCHAR(20), estimated_days SMALLINT, region_id SMALLINT FK, cover_photo_url VARCHAR(512), status VARCHAR(20) DEFAULT 'Open')`.

`route_points(id UUID PK, route_id UUID FK→routes, location_id UUID FK→locations NULL, sequence_order SMALLINT, geom GEOGRAPHY(Point,4326), notes TEXT)`.

`route_status_updates(id UUID PK, route_id UUID FK, reported_by UUID FK→users, status VARCHAR(20) (Open/Closed/Caution), comment TEXT, created_at TIMESTAMPTZ)` — журнал статусов перевалов/дорог.

### 6.6 `properties` (объекты размещения)

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| partner_id | UUID | FK→partner_profiles, NOT NULL |
| type | VARCHAR(20) | NOT NULL (GuestHouse/Hostel/Yurt/Hotel) |
| title | JSONB | NOT NULL (мультиязычное: {"ru":"...","en":"...","tj":"..."}) |
| description | JSONB | NOT NULL |
| region_id | SMALLINT | FK→regions |
| geom | GEOGRAPHY(Point,4326) | NOT NULL |
| address_text | VARCHAR(300) | NULL |
| price_per_night | NUMERIC(10,2) | NOT NULL |
| currency | CHAR(3) | DEFAULT 'TJS' |
| capacity | SMALLINT | NOT NULL |
| min_nights | SMALLINT | DEFAULT 1 |
| cancellation_policy | VARCHAR(20) | DEFAULT 'Moderate' (Flexible/Moderate/Strict) |
| status | VARCHAR(20) | DEFAULT 'Draft' (Draft/PendingReview/Published/Rejected/Archived) |
| rating_avg | NUMERIC(2,1) | DEFAULT 0 |
| reviews_count | INTEGER | DEFAULT 0 |
| created_at | TIMESTAMPTZ | DEFAULT now() |
| updated_at | TIMESTAMPTZ | NULL |
| deleted_at | TIMESTAMPTZ | NULL |

Индексы: `GIST(geom)`, `GIN(title, description)` для полнотекстового поиска, `INDEX(region_id, status)`.

### 6.7 `property_photos`

`id UUID PK, property_id UUID FK→properties, url VARCHAR(512) NOT NULL, sort_order SMALLINT DEFAULT 0, is_cover BOOLEAN DEFAULT false`.

### 6.8 `amenities` / `property_amenities`

`amenities(id SMALLINT PK, code VARCHAR(30) UNIQUE, icon VARCHAR(50), name_ru/name_en/name_tj VARCHAR(100))` — Wi-Fi, горячая вода, парковка, питание, отопление и т.д.

`property_amenities(property_id UUID FK, amenity_id SMALLINT FK, PRIMARY KEY(property_id, amenity_id))`.

### 6.9 `property_availability`

`id UUID PK, property_id UUID FK→properties, date DATE NOT NULL, is_available BOOLEAN DEFAULT true, UNIQUE(property_id, date)` — используется для блокировки занятых дат; индекс `INDEX(property_id, date)`.

### 6.10 `tours`

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| partner_id | UUID | FK→partner_profiles |
| title | JSONB | NOT NULL |
| description | JSONB | NOT NULL |
| route_id | UUID | FK→routes, NULL |
| duration_days | SMALLINT | NOT NULL |
| price_per_person | NUMERIC(10,2) | NOT NULL |
| min_group_size | SMALLINT | DEFAULT 1 |
| max_group_size | SMALLINT | NOT NULL |
| includes | TEXT | NULL |
| excludes | TEXT | NULL |
| status | VARCHAR(20) | DEFAULT 'Draft' |
| rating_avg | NUMERIC(2,1) | DEFAULT 0 |

`tour_departures(id UUID PK, tour_id UUID FK→tours, start_date DATE, seats_total SMALLINT, seats_booked SMALLINT DEFAULT 0)`.

`tour_itinerary_days(id UUID PK, tour_id UUID FK→tours, day_number SMALLINT, title VARCHAR(200), description TEXT)`.

### 6.11 `bookings`

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| booking_type | VARCHAR(20) | NOT NULL (Property/Tour) |
| property_id | UUID | FK→properties, NULL |
| tour_departure_id | UUID | FK→tour_departures, NULL |
| tourist_id | UUID | FK→users, NOT NULL |
| check_in | DATE | NULL |
| check_out | DATE | NULL |
| guests_count | SMALLINT | NOT NULL |
| total_price | NUMERIC(10,2) | NOT NULL |
| currency | CHAR(3) | DEFAULT 'TJS' |
| status | VARCHAR(20) | NOT NULL DEFAULT 'Pending' |
| hold_expires_at | TIMESTAMPTZ | NULL |
| guest_comment | VARCHAR(500) | NULL |
| created_at | TIMESTAMPTZ | DEFAULT now() |

CHECK-ограничение: ровно одно из `property_id` / `tour_departure_id` заполнено.

`booking_status_history(id UUID PK, booking_id UUID FK→bookings, status VARCHAR(20), changed_by UUID FK→users NULL, changed_at TIMESTAMPTZ DEFAULT now(), comment VARCHAR(300))`.

### 6.12 `payments`

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| booking_id | UUID | FK→bookings, NOT NULL |
| provider | VARCHAR(20) | NOT NULL (KortiMilli/Alif/Stripe) |
| provider_transaction_id | VARCHAR(128) | NULL |
| amount | NUMERIC(10,2) | NOT NULL |
| currency | CHAR(3) | NOT NULL |
| commission_amount | NUMERIC(10,2) | NOT NULL |
| status | VARCHAR(20) | NOT NULL (Initiated/Authorized/Captured/Failed/Refunded) |
| idempotency_key | VARCHAR(64) | UNIQUE |
| created_at | TIMESTAMPTZ | DEFAULT now() |

### 6.13 `reviews`

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| booking_id | UUID | FK→bookings, UNIQUE, NOT NULL |
| author_id | UUID | FK→users |
| rating_cleanliness | SMALLINT | 1–5 |
| rating_location | SMALLINT | 1–5 |
| rating_accuracy | SMALLINT | 1–5 |
| rating_hospitality | SMALLINT | 1–5 |
| rating_overall | NUMERIC(2,1) | вычисляется как среднее |
| text | TEXT | NULL |
| partner_reply | TEXT | NULL |
| status | VARCHAR(20) | DEFAULT 'PendingModeration' (PendingModeration/Published/Rejected) |
| created_at | TIMESTAMPTZ | DEFAULT now() |

`review_photos(id UUID PK, review_id UUID FK→reviews, url VARCHAR(512))`.

### 6.14 `favorites`

`id UUID PK, user_id UUID FK→users, property_id UUID FK→properties NULL, tour_id UUID FK→tours NULL, created_at TIMESTAMPTZ DEFAULT now(), UNIQUE(user_id, property_id, tour_id)`.

### 6.15 `notifications`

`id UUID PK, user_id UUID FK→users, type VARCHAR(40), title VARCHAR(200), body TEXT, is_read BOOLEAN DEFAULT false, channel VARCHAR(10) (Email/SMS/Push), created_at TIMESTAMPTZ DEFAULT now()`.

### 6.16 `gbao_permit_applications`

| Поле | Тип | Constraints |
|---|---|---|
| id | UUID | PK |
| tourist_id | UUID | FK→users |
| passport_number | VARCHAR(50) | NOT NULL (хранится зашифрованным) |
| full_name | VARCHAR(200) | NOT NULL |
| nationality | VARCHAR(100) | NOT NULL |
| trip_start_date | DATE | NOT NULL |
| trip_end_date | DATE | NOT NULL |
| route_description | TEXT | NULL |
| passport_scan_url | VARCHAR(512) | NOT NULL |
| status | VARCHAR(20) | DEFAULT 'Submitted' (Submitted/InReview/Approved/Rejected) |
| operator_comment | TEXT | NULL |
| created_at | TIMESTAMPTZ | DEFAULT now() |

### 6.17 Прочие служебные таблицы

- `refresh_tokens(id UUID PK, user_id UUID FK, token_hash VARCHAR(512), expires_at TIMESTAMPTZ, revoked_at TIMESTAMPTZ NULL, created_by_ip VARCHAR(45))`
- `audit_log(id UUID PK, user_id UUID FK NULL, action VARCHAR(100), entity_type VARCHAR(50), entity_id UUID, payload JSONB, created_at TIMESTAMPTZ DEFAULT now())`
- `support_tickets(id UUID PK, user_id UUID FK, subject VARCHAR(200), message TEXT, status VARCHAR(20) DEFAULT 'Open', created_at TIMESTAMPTZ)`
- `app_settings(key VARCHAR(100) PK, value JSONB, description VARCHAR(300))` — комиссии, лимиты, фичефлаги
- `translations(id UUID PK, entity_type VARCHAR(30), entity_id UUID, lang VARCHAR(5), field VARCHAR(50), value TEXT, is_machine_translated BOOLEAN DEFAULT false)` — для контента, не покрытого JSONB-полями

### 6.18 ER-диаграмма (упрощённо, текстовое представление связей)

```
users 1───1 partner_profiles
users 1───* bookings (как tourist)
users 1───* reviews (как author)
users 1───* favorites
users *───* roles (через user_roles)

partner_profiles 1───* properties
partner_profiles 1───* tours

properties 1───* property_photos
properties 1───* property_availability
properties *───* amenities (через property_amenities)
properties 1───* bookings

tours 1───* tour_departures
tours 1───* tour_itinerary_days
tour_departures 1───* bookings

bookings 1───1 payments (может быть несколько при retry)
bookings 1───1 reviews
bookings 1───* booking_status_history

routes 1───* route_points
routes 1───* route_status_updates
route_points *───1 locations

regions 1───* locations
regions 1───* properties
```


---

## 7. REST API — спецификация эндпоинтов

Базовый префикс: `/api/v1`. Формат тела запроса/ответа — JSON. Аутентификация — `Authorization: Bearer {jwt}`, где указано «Auth: —» — эндпоинт публичный.

### 7.1 Auth

| Метод | Путь | Auth | Описание | Тело запроса | Ответ |
|---|---|---|---|---|---|
| POST | `/auth/register` | — | Регистрация туриста | `{email, password, firstName, lastName, preferredLanguage}` | 201, `{userId}` |
| POST | `/auth/register-partner` | — | Регистрация партнёра | `{email, phone, password, businessName, partnerType}` | 201, `{userId}` |
| POST | `/auth/login` | — | Вход | `{email, password}` | 200, `{accessToken, refreshTokenExpiresAt}` + httpOnly cookie |
| POST | `/auth/login-google` | — | Вход через Google | `{idToken}` | 200, `{accessToken}` |
| POST | `/auth/refresh` | — (cookie) | Обновление access token | — | 200, `{accessToken}` |
| POST | `/auth/logout` | Tourist+ | Выход | — | 204 |
| POST | `/auth/verify-phone` | Partner | Подтверждение OTP | `{code}` | 200 |
| POST | `/auth/resend-otp` | Partner | Повторная отправка OTP | — | 200 / 429 (rate limit) |
| POST | `/auth/forgot-password` | — | Запрос сброса пароля | `{email}` | 200 (всегда, без утечки наличия email) |
| POST | `/auth/reset-password` | — | Сброс пароля | `{token, newPassword}` | 200 |

### 7.2 Users / Profile

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| GET | `/users/me` | Tourist+ | Текущий профиль |
| PATCH | `/users/me` | Tourist+ | Обновление профиля (`firstName, lastName, avatarUrl, preferredLanguage, countryCode`) |
| GET | `/users/me/bookings` | Tourist | Список своих бронирований (с пагинацией и фильтром по статусу) |
| GET | `/users/me/favorites` | Tourist | Список избранного |
| POST | `/users/me/favorites` | Tourist | Добавить в избранное `{propertyId или tourId}` |
| DELETE | `/users/me/favorites/{id}` | Tourist | Удалить из избранного |
| GET | `/partners/me` | Partner | Профиль партнёра + статистика |
| PATCH | `/partners/me` | Partner | Обновление профиля партнёра |
| POST | `/partners/me/documents` | Partner | Загрузка документа верификации (multipart/form-data) |

### 7.3 Properties (каталог размещения)

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| GET | `/properties` | — | Список с фильтрами: `?region=&priceMin=&priceMax=&type=&amenities=&checkIn=&checkOut=&guests=&sort=&page=&pageSize=` |
| GET | `/properties/{id}` | — | Карточка объекта (включая фото, удобства, рейтинг, доступность) |
| GET | `/properties/search` | — | Полнотекстовый + геопоиск: `?q=&lat=&lng=&radiusKm=` |
| POST | `/properties` | Partner | Создание объявления (статус Draft) |
| PUT | `/properties/{id}` | Partner (own) | Обновление объявления |
| POST | `/properties/{id}/photos` | Partner (own) | Загрузка фото (multipart, до 20 файлов) |
| DELETE | `/properties/{id}/photos/{photoId}` | Partner (own) | Удаление фото |
| POST | `/properties/{id}/submit-for-review` | Partner (own) | Отправка на модерацию (Draft → PendingReview) |
| PATCH | `/properties/{id}/availability` | Partner (own) | Обновление календаря: `{dates: [{date, isAvailable}]}` |
| DELETE | `/properties/{id}` | Partner (own)/Admin | Архивация объявления |

### 7.4 Tours / Guides

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| GET | `/tours` | — | Список туров с фильтрами |
| GET | `/tours/{id}` | — | Карточка тура (маршрут по дням, даты выезда) |
| POST | `/tours` | Partner | Создание тура |
| PUT | `/tours/{id}` | Partner (own) | Обновление |
| POST | `/tours/{id}/departures` | Partner (own) | Добавление даты выезда `{startDate, seatsTotal}` |
| POST | `/tours/{id}/submit-for-review` | Partner (own) | На модерацию |

### 7.5 Bookings

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| POST | `/bookings` | Tourist | Создание бронирования (soft-hold 15 мин) `{bookingType, propertyId/tourDepartureId, checkIn, checkOut, guestsCount, guestComment}`, заголовок `Idempotency-Key` |
| GET | `/bookings/{id}` | Tourist (own)/Partner (own)/Admin | Детали бронирования |
| POST | `/bookings/{id}/cancel` | Tourist (own)/Partner (own) | Отмена `{reason}` |
| GET | `/partners/me/bookings` | Partner | Бронирования по объектам партнёра |
| POST | `/bookings/{id}/confirm-payment` | Tourist (own) | Webhook-триггер или ручное подтверждение после редиректа с платёжного шлюза |

### 7.6 Payments (webhook + клиентские)

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| POST | `/payments/{bookingId}/initiate` | Tourist (own) | Инициация оплаты, возвращает `{paymentUrl}` для редиректа на шлюз |
| POST | `/payments/webhook/stripe` | — (подпись шлюза) | Webhook от Stripe |
| POST | `/payments/webhook/kortimilli` | — (подпись шлюза) | Webhook от Корти Милли |
| GET | `/payments/{id}` | Tourist (own)/Admin | Статус платежа |

### 7.7 Reviews

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| GET | `/properties/{id}/reviews` | — | Список опубликованных отзывов с пагинацией |
| POST | `/bookings/{id}/review` | Tourist (own, только при статусе CompletedTrip) | Создание отзыва |
| POST | `/reviews/{id}/reply` | Partner (own) | Ответ партнёра на отзыв |
| PATCH | `/admin/reviews/{id}/moderate` | Moderator/Admin | `{status: Published/Rejected, reason}` |

### 7.8 Routes / Maps / POI

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| GET | `/routes` | — | Список маршрутов |
| GET | `/routes/{id}` | — | Детали маршрута с точками |
| GET | `/routes/{id}/offline-package` | — | Получить URL пакета офлайн-тайлов + JSON точек для кэширования в Service Worker |
| GET | `/locations` | — | Точки интереса с фильтром по `type`, `bbox` (bounding box) |
| POST | `/routes/{id}/status-updates` | Partner/Moderator | Сообщить статус перевала/дороги `{status, comment}` |

### 7.9 GBAO Permit

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| POST | `/gbao-applications` | Tourist | Подача заявки (multipart, скан паспорта) |
| GET | `/gbao-applications/me` | Tourist | Статус своих заявок |
| GET | `/admin/gbao-applications` | Admin | Все заявки с фильтром по статусу |
| PATCH | `/admin/gbao-applications/{id}` | Admin | Изменение статуса `{status, operatorComment}` |

### 7.10 Admin (агрегированные/служебные)

| Метод | Путь | Auth | Описание |
|---|---|---|---|
| GET | `/admin/dashboard/summary` | Admin | KPI: число бронирований, выручка, новые партнёры за период |
| GET | `/admin/users` | Admin | Список пользователей с фильтрами и поиском |
| PATCH | `/admin/users/{id}/status` | Admin | Блокировка/разблокировка |
| GET | `/admin/properties/pending` | Moderator/Admin | Очередь объявлений на модерацию |
| PATCH | `/admin/properties/{id}/moderate` | Moderator/Admin | `{status: Published/Rejected, reason}` |
| GET | `/admin/settings` | Admin | Текущие настройки (комиссии, лимиты) |
| PUT | `/admin/settings` | Admin | Обновление настроек |
| GET | `/admin/audit-log` | Admin | Журнал действий с фильтрами |

### 7.11 Формат ошибок (единый для всех эндпоинтов)

```json
{
  "type": "https://safartj.com/errors/validation",
  "title": "Validation failed",
  "status": 400,
  "detail": "One or more fields are invalid.",
  "errors": {
    "email": ["Email is already taken."],
    "checkIn": ["Check-in date must be in the future."]
  },
  "traceId": "00-abc123..."
}
```

Стандартные коды: `400` — валидация, `401` — не авторизован, `403` — нет прав, `404` — не найдено, `409` — конфликт (например, даты уже заняты), `422` — бизнес-правило нарушено, `429` — превышен лимит запросов, `500` — внутренняя ошибка.


---

## 8. Frontend (React) — детальная структура

### 8.1 Структура папок проекта

```
src/
├── app/                  # точка входа, провайдеры (Redux, Router, i18n)
│   ├── store.js
│   └── App.jsx
├── pages/                # страницы (по одной на маршрут)
├── widgets/              # крупные композиции (например, Карта с фильтрами)
├── features/             # бизнес-логика конкретных действий (booking-flow, auth, search)
│   └── booking/
│       ├── api.js        # RTK Query эндпоинты
│       ├── bookingSlice.js
│       └── components/
├── entities/             # переиспользуемые бизнес-сущности (PropertyCard, ReviewCard)
├── shared/
│   ├── ui/               # атомы дизайн-системы (Button, Input, Badge, Modal, Tabs)
│   ├── lib/               # хуки, утилиты
│   ├── api/                # базовый axios/fetch instance, baseQuery для RTK Query
│   └── config/             # константы, переменные окружения
├── locales/                # ru.json, en.json, tj.json
└── styles/                 # tailwind.config.js, глобальные стили
```

(Структура по принципу Feature-Sliced Design.)

### 8.2 Карта страниц/маршрутов

| Путь | Страница | Доступ |
|---|---|---|
| `/` | Главная | Все |
| `/search` | Каталог/поиск (объекты + туры, табы) | Все |
| `/properties/:id` | Карточка объекта размещения | Все |
| `/tours/:id` | Карточка тура | Все |
| `/map` | Интерактивная карта маршрутов и POI | Все |
| `/routes/:id` | Детали маршрута | Все |
| `/gbao-permit` | Инфо + форма заявки на пермит | Tourist (форма), остальные — только инфо |
| `/login`, `/register` | Аутентификация | Guest |
| `/booking/:propertyId` | Шаги бронирования | Tourist |
| `/checkout/:bookingId` | Оплата | Tourist |
| `/profile` | Личный кабинет туриста | Tourist |
| `/profile/bookings` | Мои бронирования | Tourist |
| `/profile/favorites` | Избранное | Tourist |
| `/partner/dashboard` | Кабинет партнёра (упрощённый, основная админка — в Blazor) | Partner |
| `/partner/listings/new` | Создание объявления | Partner |
| `/partner/listings/:id/edit` | Редактирование объявления | Partner |

### 8.3 Детальное описание ключевых экранов

#### 8.3.1 Главная страница (`/`)

Сверху вниз, поэлементно:
1. **Header**: логотип (слева), переключатель языка (RU/EN/TJ, выпадающий список с флагами), кнопка «Войти» / аватар с выпадающим меню (если авторизован: Профиль, Мои бронирования, Избранное, Выйти).
2. **Hero-блок**: фоновое изображение/видео (Памир), заголовок (H1), подзаголовок, **строка поиска** с тремя полями: Регион (select), Даты (date range picker), Гости (счётчик +/-), кнопка «Искать» (редирект на `/search` с query-параметрами).
3. **Блок «Популярные направления»**: карусель карточек региона (фото, название, количество объектов), 5–6 карточек, кнопки навигации стрелками.
4. **Блок «Топ объектов»**: сетка из 6 карточек `PropertyCard` (фото-слайдер на карточке, название, регион, цена/ночь, рейтинг — звёзды + число отзывов, иконка «избранное» в углу карточки).
5. **Блок «Маршруты»**: 3 карточки популярных маршрутов (Памирский тракт, Фанские горы, Ваханская долина) — превью карты, длительность, сложность (бейдж: Лёгкий/Средний/Сложный), кнопка «Смотреть маршрут».
6. **Блок «Как это работает»**: 3 шага с иконками (Найдите → Забронируйте → Путешествуйте).
7. **Блок отзывов туристов**: карусель цитат с фото и страной туриста.
8. **CTA-блок для партнёров**: «Разместите свой гостевой дom» + кнопка «Стать партнёром» → `/register-partner`.
9. **Footer**: колонки (О проекте, Поддержка, Для партнёров, Соцсети), переключатель валюты (TJS/USD/EUR), копирайт.

#### 8.3.2 Каталог/поиск (`/search`)

- **Левая колонка (sidebar, sticky)** — фильтры: чекбоксы типа размещения, слайдер цены (min–max), чекбоксы удобств, выбор рейтинга (мин. звёзд), кнопка «Сбросить фильтры», кнопка «Применить» (мобильная версия — фильтры в выезжающем drawer).
- **Верх правой колонки**: счётчик результатов («Найдено 47 объектов»), select сортировки (По цене ↑/↓, По рейтингу, Популярные), переключатель вида (Список / Список+Карта / Только карта).
- **Список карточек**: `PropertyCard` в вертикальном списке, пагинация снизу (кнопки «Назад/Вперёд» + номера страниц) или infinite scroll.
- **Карта (опционально справа, split-view)**: маркеры объектов, при наведении на карточку — подсветка соответствующего маркера и наоборот.
- **Пустое состояние**: иллюстрация + текст «Ничего не найдено» + кнопка «Сбросить фильтры».

#### 8.3.3 Карточка объекта (`/properties/:id`)

1. Хлебные крошки (Главная / Регион / Название).
2. Галерея фото (главное большое фото + миниатюры, открытие в полноэкранном lightbox-модальном окне по клику).
3. Заголовок (H1), регион, рейтинг (звёзды + число отзывов, якорная ссылка на блок отзывов), кнопка «В избранное» (иконка сердца).
4. Блок описания (мультиязычный текст, раскрывающийся «Показать полностью» если длинный).
5. Блок удобств — сетка иконок с подписями.
6. Карта расположения (мини-карта MapLibre с одним маркером).
7. **Правая sticky-панель бронирования**: цена/ночь крупно, поля «Заезд» / «Выезд» (date picker, блокирует занятые даты по календарю), счётчик гостей, итоговая сумма (авторасчёт: цена × количество ночей + сервисный сбор), кнопка «Забронировать» (редирект на `/booking/:id` с предзаполненными параметрами).
8. Блок отзывов: средние оценки по 4 критериям (полоски прогресса), список отзывов (автор, страна, дата, оценка, текст, фото), пагинация «Показать ещё».
9. Блок «Похожие объекты» — карусель из 4 карточек.

#### 8.3.4 Процесс бронирования (`/booking/:propertyId`)

Многошаговая форма (степпер сверху: 1. Детали → 2. Контакты → 3. Оплата):
- Шаг 1: подтверждение дат/гостей, отображение политики отмены, поле комментария (textarea, лимит 500 символов со счётчиком).
- Шаг 2: контактные данные туриста (если не заполнены в профиле) — имя, телефон, email.
- Шаг 3: выбор способа оплаты (radio: карта Корти Милли/Алиф или международная карта через Stripe), чекбокс согласия с условиями (обязателен), кнопка «Оплатить {сумма}» — disabled пока не выбран способ оплаты и не отмечен чекбокс.
- Таймер soft-hold: видимый countdown «Бронь удерживается: 14:32» с предупреждением при <2 минутах.

#### 8.3.5 Интерактивная карта (`/map`)

- Полноэкранная карта MapLibre.
- Левая панель: список маршрутов (сворачиваемая), переключатели слоёв (POI: показать/скрыть туалеты, заправки, погранпосты, медпункты).
- Кнопка «Скачать офлайн-карту региона» — индикатор прогресса загрузки, после загрузки — бейдж «Доступно офлайн».
- Клик по маркеру POI — всплывающая карточка (popup) с фото, описанием, статусом верификации.
- Индикатор статуса перевалов — цветные иконки на маршруте (зелёный — открыт, жёлтый — осторожно, красный — закрыт), с датой последнего обновления.

#### 8.3.6 Личный кабинет туриста (`/profile/bookings`)

- Табы: Предстоящие / Прошедшие / Отменённые.
- Карточка бронирования: фото объекта, название, даты, статус (цветной бейдж), сумма, кнопка действия (Отменить / Оставить отзыв / Повторить бронирование).

### 8.4 Адаптивность

Брейкпоинты Tailwind по умолчанию: `sm 640px / md 768px / lg 1024px / xl 1280px`. Mobile-first вёрстка обязательна — основная часть туристов открывает сайт с телефона в дороге. Sticky-панель бронирования на мобильном превращается в нижнюю закреплённую полосу с ценой и кнопкой «Забронировать», открывающей шаги в полноэкранном виде.

### 8.5 PWA / офлайн-режим

- Манифест (`manifest.json`) с иконками, возможность «Установить на главный экран».
- Service Worker кэширует: статичные ассеты, последние просмотренные карточки объектов, скачанные офлайн-карты маршрутов.
- Индикатор состояния сети в UI (баннер «Вы офлайн — показаны сохранённые данные»).


---

## 9. Админ-панель (Blazor WebAssembly) — детальная структура

### 9.1 Общая структура layout

- **Левый sidebar** (сворачиваемый): логотип, пункты меню с иконками (Dashboard, Пользователи, Объекты размещения, Туры, Бронирования, Платежи, Отзывы, GBAO-заявки, Маршруты/POI, Контент (CMS), Настройки, Журнал действий), пункт меню активен — подсвечен.
- **Верхняя панель**: хлебные крошки, поиск (глобальный, Ctrl+K), переключатель темы (светлая/тёмная), уведомления (колокольчик с бейджем счётчика), аватар администратора с меню (Профиль, Выйти).
- **Основная область**: контент страницы.

### 9.2 Dashboard (`/admin`)

- 4 KPI-карточки сверху: Бронирований за 30 дней, Выручка платформы (комиссия), Новых партнёров, Активных объявлений — каждая с числом, процентом изменения к прошлому периоду (стрелка вверх/вниз, цвет зелёный/красный).
- График динамики бронирований по дням (линейный график, переключатель периода: 7д/30д/90д/год).
- Круговая диаграмма распределения бронирований по регионам.
- Таблица «Последние бронирования» (10 строк): ID, турист, объект, даты, сумма, статус (цветной бейдж), ссылка «Подробнее».
- Блок «Требует внимания»: счётчики — объявлений на модерации, отзывов на модерации, GBAO-заявок в обработке, с прямыми ссылками на соответствующие очереди.

### 9.3 Управление пользователями (`/admin/users`)

- Таблица (MudTable) с колонками: Аватар, Имя, Email, Роль (бейдж), Статус (Активен/Заблокирован — переключатель toggle прямо в строке), Дата регистрации, Действия (иконки: Просмотр, Блокировка, Удаление — с модальным подтверждением).
- Верх таблицы: поле поиска (по имени/email), фильтр по роли (select), фильтр по статусу, кнопка экспорта в CSV.
- Пагинация снизу таблицы (выбор количества строк на странице: 25/50/100).
- Страница детали пользователя (`/admin/users/{id}`): вкладки — Профиль, История бронирований, История платежей (если партнёр), Журнал действий пользователя.

### 9.4 Управление объектами размещения (`/admin/properties`)

- Табы вверху: Все / На модерации / Опубликованные / Отклонённые / В архиве.
- Таблица: Фото (миниатюра), Название, Партнёр, Регион, Цена, Статус, Рейтинг, Дата создания, Действия.
- Страница модерации объявления (`/admin/properties/{id}/review`): просмотр всех полей объявления как видит турист (превью), галерея фото с возможностью открыть полноразмерно, чек-лист модератора (фото соответствуют описанию / цена адекватна / нет запрещённого контента — чекбоксы), текстовое поле причины отказа (обязательно при отклонении), кнопки «Опубликовать» (зелёная) и «Отклонить» (красная).

### 9.5 Управление турами/гидами (`/admin/tours`)

Аналогичная структура таблице объектов размещения + вложенная таблица дат выезда (departures) с количеством занятых/свободных мест.

### 9.6 Бронирования (`/admin/bookings`)

- Таблица с фильтрами по статусу, диапазону дат, региону.
- Карточка бронирования: полная история статусов (timeline-компонент), данные платежа, кнопка «Принудительная отмена с возвратом средств» (только для Admin, с обязательным комментарием — попадает в audit_log).

### 9.7 Платежи и финансы (`/admin/payments`)

- Таблица транзакций: ID, бронирование, провайдер, сумма, комиссия платформы, статус, дата.
- Блок «Выплаты партнёрам»: список партнёров с накопленным балансом к выплате, кнопка «Сформировать реестр выплат» (экспорт в Excel/CSV для бухгалтерии на MVP), отметка «Выплачено» вручную.
- Графики: выручка по месяцам, средний чек.

### 9.8 Модерация отзывов (`/admin/reviews`)

- Очередь отзывов со статусом `PendingModeration`: текст отзыва, оценки, фото, объект/турист, кнопки «Опубликовать» / «Отклонить» (с указанием причины из выпадающего списка: спам, оскорбления, нерелевантно, другое).

### 9.9 GBAO-заявки (`/admin/gbao-applications`)

- Таблица: турист, даты поездки, маршрут, статус, дата подачи.
- Карточка заявки: данные туриста, скан паспорта (просмотр), поле комментария оператора, выпадающий список смены статуса (Submitted → InReview → Approved/Rejected), при смене статуса — автоматическое уведомление туристу.

### 9.10 Маршруты и POI (`/admin/routes`)

- Список маршрутов с возможностью создания/редактирования через форму с картой (клик по карте добавляет точку маршрута).
- Очередь пользовательских предложений POI (добавленных партнёрами) — подтверждение/отклонение с модерацией координат и описания.
- Управление статусами перевалов — список с историей изменений.

### 9.11 Контент (CMS) (`/admin/content`)

- Управление статичными страницами (О проекте, Визовая информация по странам, FAQ) — WYSIWYG-редактор (например, интеграция с Quill через JS-interop в Blazor) с мультиязычными вкладками (RU/EN/TJ).
- Управление переводами интерфейса (таблица ключ → значение по языкам, поиск по ключу).

### 9.12 Настройки (`/admin/settings`)

- Форма системных параметров: комиссия платформы (%), длительность soft-hold (минуты), список поддерживаемых языков, курсы валют (ручной override автокурса), включение/выключение фичефлагов (например, «Чат» — выключен на MVP).

### 9.13 Журнал действий (`/admin/audit-log`)

- Таблица: дата/время, пользователь, действие, тип сущности, ID сущности, IP-адрес. Фильтры по пользователю, типу действия, диапазону дат. Только просмотр, без редактирования.

### 9.14 Права доступа внутри админки

| Раздел | Moderator | Admin |
|---|:---:|:---:|
| Dashboard | ✔ (ограниченные виджеты) | ✔ полный |
| Пользователи | ✘ просмотр своих заявок | ✔ |
| Модерация объектов/туров | ✔ | ✔ |
| Модерация отзывов | ✔ | ✔ |
| Бронирования | ✘ просмотр | ✔ управление |
| Платежи/финансы | ✘ | ✔ |
| GBAO-заявки | ✔ обработка | ✔ |
| Контент/CMS | ✘ | ✔ |
| Настройки | ✘ | ✔ |
| Журнал действий | ✘ | ✔ |


---

## 10. Нефункциональные требования

### 10.1 Производительность

- Время ответа API для 95% запросов каталога — не более 300 мс при кэшировании в Redis.
- Время первой отрисовки (FCP) главной страницы — не более 2 секунд на 3G-соединении (актуально, учитывая слабую связь в регионах поездки).
- Изображения — обязательная конвертация в WebP, responsive `srcset`, lazy loading для всех изображений вне первого экрана.

### 10.2 Безопасность

- Соответствие базовым принципам OWASP Top 10: защита от SQL-инъекций (параметризованные запросы через EF Core), XSS (санитизация пользовательского ввода в отзывах/описаниях), CSRF (SameSite cookies для refresh token).
- Пароли — хеширование через ASP.NET Core Identity (PBKDF2/Argon2).
- Чувствительные данные (номер паспорта в GBAO-заявках, платёжные реквизиты партнёров) — шифрование на уровне столбца (AES-256) перед записью в БД.
- Rate limiting на эндпоинты аутентификации и создания бронирований (защита от брутфорса и спам-бронирований) — через ASP.NET Core Rate Limiting middleware + Redis.
- HTTPS обязателен везде, HSTS-заголовок.

### 10.3 Доступность (a11y)

- Соответствие WCAG 2.1 уровня AA для ключевых пользовательских сценариев (поиск, бронирование): контрастность текста, доступность с клавиатуры, ARIA-атрибуты для интерактивных элементов, альтернативный текст для изображений.

### 10.4 Локализация

- RU, EN, TJ на старте интерфейса; контент объявлений — мультиязычный с возможностью добавления FA (для иранских туристов) и ZH (для китайских) в фазе 2.
- Формат дат/валют — согласно выбранной локали пользователя.

### 10.5 Масштабируемость

- Stateless backend (вся сессионная информация — в JWT/Redis), что позволяет горизонтально масштабировать API за балансировщиком.
- База данных — вертикальное масштабирование на старте, партиционирование таблицы `audit_log` по дате при росте объёма.

### 10.6 SEO

- Server-side rendering или pre-rendering критичных публичных страниц (главная, карточки объектов, маршруты) — рассмотреть Vite SSR-плагин или статическую генерацию для SEO-критичных URL, поскольку органический трафик из поиска — основной канал привлечения «дальних» туристов.
- Мета-теги Open Graph для шеринга карточек объектов в соцсетях.
- `sitemap.xml`, `robots.txt`, семантическая разметка Schema.org (`LodgingBusiness`, `Review`) для карточек объектов.


---

## 11. Интеграции с внешними сервисами

| Сервис | Назначение | Этап |
|---|---|---|
| Корти Милли / Алиф Молия API | Приём платежей локальными картами | MVP |
| Stripe | Приём платежей иностранными картами | MVP |
| Google OAuth | Упрощённая регистрация туристов | MVP |
| SMS-провайдер (Tcell/Megafon Tajikistan) | OTP-верификация партнёров | MVP |
| SendGrid/Postmark | Транзакционные email | MVP |
| MapTiler / OpenStreetMap | Тайлы карт и геокодинг | MVP |
| S3-совместимое хранилище | Хранение фото, документов, офлайн-пакетов карт | MVP |
| Национальный банк Таджикистана (курсы валют) | Автоконвертация TJS↔USD/EUR | MVP |
| Государственный сервис оформления GBAO-пермита (при наличии открытого API) | Прямая подача заявок | Фаза 2 |
| SignalR (собственный) | Real-time чат турист-партнёр | Фаза 2 |
| Push-уведомления (Web Push API) | Уведомления в PWA | Фаза 2 |

---

## 12. Этапы разработки (Roadmap)

### Фаза 0 — Подготовка (2–3 недели)
Финализация дизайн-системы, настройка репозиториев, CI/CD, базовая инфраструктура (Docker, БД, окружения dev/stage/prod).

### Фаза 1 — MVP (10–14 недель)
- Backend: модули Auth, Users, Properties, Bookings, Payments (базовый), Reviews.
- Frontend: Главная, Каталог, Карточка объекта, Бронирование, Профиль, Аутентификация.
- Админка: Dashboard, Пользователи, Модерация объектов, Бронирования.
- БД: полная схема из раздела 6 (кроме модулей фазы 2).
- Покрытие: Душанбе, Памирский тракт, Фанские горы.
- Без: чата, push-уведомлений, мобильного приложения, прямой интеграции с госсервисом GBAO.

### Фаза 2 — Расширение (8–10 недель)
Модуль Tours/Guides полностью, GBAO-заявки (полуавтоматический процесс), офлайн-карты (PWA), CMS для контента, многоязычность TJ, платное продвижение партнёров, выплаты партнёрам через реестры.

### Фаза 3 — Масштабирование (далее)
Мобильное приложение (React Native, переиспользование части бизнес-логики), real-time чат, B2B-API для туроператоров, расширение регионов, ML-рекомендации.

---

## 13. Критерии приёмки (Definition of Done) для MVP

- Турист может зарегистрироваться, найти объект размещения по фильтрам, открыть карточку, выбрать даты, пройти процесс бронирования и оплатить картой (тестовый режим платёжного шлюза — обязателен перед продакшеном).
- Партнёр может зарегистрироваться, пройти верификацию, создать объявление с фото, отправить на модерацию и увидеть его опубликованным после одобрения модератором.
- Модератор может просмотреть очередь объявлений и отзывов, опубликовать или отклонить с указанием причины.
- Администратор видит Dashboard с реальными агрегированными метриками из БД.
- Все публичные страницы корректно отображаются на мобильном экране (375px) и десктопе (1440px).
- Интерфейс переключается между RU/EN без перезагрузки страницы.
- Все эндпоинты из раздела 7 покрыты Swagger-документацией и минимум одним интеграционным тестом.
- Базовые меры безопасности (раздел 10.2) реализованы и проверены автоматическим сканером (например, OWASP ZAP baseline scan) перед релизом.

---

## 14. Глоссарий

- **GBAO** — Горно-Бадахшанская автономная область, требует отдельного разрешения (пермита) на въезд для иностранцев.
- **Soft-hold** — временная блокировка дат бронирования до завершения оплаты.
- **Партнёр** — поставщик услуг на платформе (владелец гостевого дома, гид, водитель).
- **POI** — Point of Interest, точка интереса на карте.
- **PWA** — Progressive Web App, веб-приложение с возможностью офлайн-работы и установки на устройство.
- **MVP** — Minimum Viable Product, минимально жизнеспособный продукт.

---

*Конец документа.*
