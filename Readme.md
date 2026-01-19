# Distributed Payment Processing System

> Микросервисная система обработки заказов и платежей с гарантией exactly-once delivery

[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![React 19](https://img.shields.io/badge/React-19-61DAFB?logo=react)](https://react.dev/)
[![Apache Kafka](https://img.shields.io/badge/Kafka-7.9.1-231F20?logo=apache-kafka)](https://kafka.apache.org/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql)](https://www.postgresql.org/)
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker)](https://docs.docker.com/compose/)

## О проекте

Распределенная система для обработки платежных операций, демонстрирующая современные подходы к разработке надежных микросервисов. Проект реализует сложные паттерны распределенных систем и обеспечивает **консистентность данных** в асинхронной среде.

### Ключевые особенности

- **Event-Driven Architecture** — асинхронная коммуникация через Apache Kafka
- **Transactional Outbox/Inbox Pattern** — гарантия exactly-once delivery
- **Optimistic Concurrency Control** — безопасное параллельное изменение данных
- **Clean Architecture** — разделение на Domain, UseCases, Infrastructure, Web
- **API Gateway Pattern** — единая точка входа для клиентов
- **MVVM на фронтенде** — четкое разделение логики и представления

### Микросервисы

#### 1. **Orders Service**
Управление заказами и их жизненным циклом
- Создание заказов
- Отслеживание статусов (New → Completed/Cancelled)
- Transactional Outbox для отправки запросов на оплату

#### 2. **Payments Service**
Обработка платежных операций
- Управление счетами пользователей
- Пополнение и списание средств
- Transactional Inbox для обработки запросов
- Optimistic locking для предотвращения race conditions

#### 3. **API Gateway**
Единая точка входа, проксирующая запросы к микросервисам
- CORS для фронтенда
- Swagger UI для документации API
- Reverse proxy для всех эндпоинтов

## Технические решения

### 1. Transactional Outbox Pattern

**Проблема:** как гарантировать отправку сообщения в Kafka при сохранении данных в БД?

**Решение:** в одной транзакции записываются данные + сообщение в таблицу Outbox. Background service читает непрочитанные сообщения и отправляет их в Kafka.
```
OrdersService.Infrastructure/SendPaymentRequestOutbox.cs
```

### 2. Transactional Inbox Pattern

**Проблема:** как обработать сообщение из Kafka ровно один раз?

**Решение:** при получении сообщения оно сохраняется в таблицу Inbox с флагом `IsProcessed = false`. Обработка происходит в транзакции:

```
PaymentsService.Infrastructure/RequestProcessingService.cs
```

### 3. FOR UPDATE SKIP LOCKED

**Проблема:** при масштабировании несколько инстансов сервиса могут читать одни и те же записи.

**Решение:** `FOR UPDATE SKIP LOCKED` блокирует строку для обновления, но пропускает уже заблокированные строки. Это предотвращает дубликаты и повышает производительность.

### 4. Optimistic Concurrency Control

**Проблема:** два параллельных запроса пытаются изменить баланс одного счета.

**Решение:** EF Core `[Timestamp]` с автоматическим retry при `DbUpdateConcurrencyException`:

```csharp
// PaymentsService.Domain/Account.cs
[Timestamp]
public byte[]? RowVersion { get; set; }

// PaymentsService.Infrastructure/AccountsRepository.cs
// При конфликте автоматически перечитывает данные и повторяет операцию
```

### 5. Clean Architecture

Каждый микросервис структурирован по слоям:

```
Service/
├── Domain/          # Доменные модели, без зависимостей
├── UseCases/        # Бизнес-логика, интерфейсы
├── Infrastructure/  # Реализация БД, Kafka, Background Services
└── Web/             # API endpoints, Program.cs
```

## Быстрый старт

### Требования
- Docker & Docker Compose

### Запуск

```bash
# Запуск всех сервисов
docker compose up --build -d

# Проверка статуса
docker compose ps
```

### Доступ

- **Frontend:** http://localhost:3000
- **API Gateway + Swagger:** http://localhost:8000/swagger/index.html
- **Payments Service:** http://localhost:5010
- **Orders Service:** http://localhost:5020
- **Kafka:** localhost:9092

### Остановка

```bash
# С сохранением данных
docker compose down

# С очисткой БД
docker compose down -v
```

## API Endpoints

### Payments Service

| Метод | Endpoint | Описание |
|-------|----------|----------|
| POST | `/api/create-account` | Создать счет с указанным ID |
| POST | `/api/replenish-account` | Пополнить счет на указанную сумму |
| GET | `/api/account-balance/{id}` | Получить баланс счета |
| GET | `/api/accounts` | Список всех счетов |

### Orders Service

| Метод | Endpoint | Описание |
|-------|----------|----------|
| POST | `/api/create-order` | Создать заказ (JSON: userId, amount, description) |
| GET | `/api/orders` | Список всех заказов |
| GET | `/api/orders/{id}` | Получить заказ по ID (Guid) |
| GET | `/api/orders/statuses` | Список статусов всех заказов |
| GET | `/api/orders/statuses/{id}` | Статус конкретного заказа |

### Пример создания заказа

```json
POST /api/create-order
{
  "userId": 1,
  "amount": 1000,
  "description": "Оплата подписки"
}
```

**Бизнес-логика:**
- Если на счете недостаточно средств → статус `Cancelled`
- Если счет не существует → статус `Cancelled`
- При успешной оплате → статус `Completed`
- Баланс не может быть отрицательным

## Процесс обработки заказа

```
1. OrdersService.CreateOrderAsync()
   ↓ Транзакция: Orders + PaymentRequestOutbox
   
2. RequestSender (Background Service)
   ↓ Читает Outbox → Отправляет в Kafka
   
3. PaymentsService.RequestConsumer
   ↓ Получает из Kafka → Сохраняет в PaymentRequestInbox
   
4. RequestProcessingService (Background Service)
   ↓ Читает Inbox → Обрабатывает → Записывает в ResponseOutbox
   ↓ Все в одной транзакции с retry при concurrency
   
5. ResponseSender (Background Service)
   ↓ Читает ResponseOutbox → Отправляет в Kafka
   
6. OrdersService.ResponseConsumer
   ↓ Получает результат → Обновляет статус заказа
```

## Тестирование

Проект включает тесты:

```bash
dotnet test Tests/Tests.csproj
```

**Покрытие:**
- `AccountsRepositoryTests` — тесты репозитория счетов
- `AccountsServiceTests` — тесты бизнес-логики
- `OrdersReadonlyRepositoryTests` — тесты чтения заказов

## Технологический стек

### Backend
- **.NET 9** — основной фреймворк
- **ASP.NET Core** — веб-фреймворк, минимальные API
- **Entity Framework Core** — ORM с миграциями
- **PostgreSQL** — основная БД для каждого сервиса
- **Apache Kafka** — брокер сообщений
- **Confluent.Kafka** — .NET клиент для Kafka
- **xUnit** — тестирование

### Frontend
- **React** — UI библиотека
- **TypeScript** — типобезопасность
- **Material-UI** — компоненты
- **Vite** — сборщик и dev server
- **MVVM Pattern** — архитектура фронтенда

### DevOps
- **Docker** — контейнеризация
- **Docker Compose** — оркестрация
- **Zookeeper** — координация Kafka
