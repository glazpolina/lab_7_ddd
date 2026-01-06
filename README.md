# Лабораторная работа 7: Архитектура, слои и DDD-lite

Реализация системы оплаты заказа с использованием слоистой архитектуры и принципов DDD.

Проект разделен на три основных слоя:

### 1. Domain (Доменный слой)
Содержит бизнес-логику и доменные модели:
- Order - сущность заказа
- OrderLine - часть агрегата заказа
- Money - value object для денежных сумм
- OrderStatus - перечисление статусов заказа

**Инварианты:**
-  Нельзя оплатить пустой заказ
-  Нельзя оплатить заказ повторно
-  После оплаты нельзя менять строки заказа
-  Итоговая сумма равна сумме строк

### 2. Application (Слой приложения)
Содержит use-case и интерфейсы:
- PayOrderUseCase - основной сценарий оплаты заказа
- IOrderRepository - интерфейс репозитория
- IPaymentGateway - интерфейс платежного шлюза
- PaymentResult - DTO для результата оплаты

### 3. Infrastructure (Слой инфраструктуры)
Содержит реализации интерфейсов:
- InMemoryOrderRepository - реализация репозитория в памяти
- FakePaymentGateway - имитация платежного шлюза

## Структура проекта
```csharp
PaymentSystem/
├── PaymentSystem.csproj
├── Program.cs  #пример работы
├── Domain/
│   ├── Order.cs
│   ├── OrderLine.cs
│   ├── Money.cs
│   └── OrderStatus.cs
├── Application/
│   ├── PayOrderUseCase.cs
│   ├── PaymentResult.cs
│   ├── IOrderRepository.cs
│   └── IPaymentGateway.cs
├── Infrastructure/
│   ├── InMemoryOrderRepository.cs
│   └── FakePaymentGateway.cs
└── Tests/
    └── PayOrderUseCaseTests.cs
