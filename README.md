# bpo-test-task

Короткий тестовый API для работы с заказчиками, товарами, пользователями и заказами.

## Запуск через Docker

Нужен установленный Docker Desktop.

```powershell
docker compose up -d --build
```

После запуска:

- API: http://localhost:8080
- Swagger: http://localhost:8080/swagger
- Healthcheck: http://localhost:8080/health
- PostgreSQL с хоста: `localhost:5433`
- PostgreSQL внутри Docker-сети: `postgres:5432`

Миграции применяются автоматически при старте API.

## Тестовый менеджер

При старте приложение создаёт тестового менеджера, если в базе ещё нет ни одного пользователя с ролью `Manager`.

```text
login: ja_zoomer
password: 1q2w3e4r5t
```

## Как быстро потестировать

1. Откройте Swagger: http://localhost:8080/swagger
2. Выполните `POST /api/auth/login`.
3. Тело запроса:

```json
{
  "login": "ja_zoomer",
  "password": "1q2w3e4r5t"
}
```

После успешного логина API вернёт токены и установит auth-cookie. Затем можно вызывать manager-endpoints: заказчики, товары, пользователи, подтверждение и завершение заказов.

## Тестовые данные и сценарии проверки

### Стартовый менеджер

```json
{
  "login": "ja_zoomer",
  "password": "1q2w3e4r5t"
}
```

### Основной сценарий проверки

1. Авторизация менеджера

`POST /api/auth/login`

```json
{
  "login": "ja_zoomer",
  "password": "1q2w3e4r5t"
}
```

Ожидаемый результат: `200 OK`.

Из ответа сохранить `accessToken` и авторизоваться в Swagger.

2. Создание заказчика

`POST /api/customers/create`

```json
{
  "name": "ООО Ромашка",
  "code": "1234-2026",
  "address": "Москва, ул. Тестовая, 1",
  "discount": 10
}
```

Ожидаемый результат: `200 OK`.

Из ответа сохранить `customerId`.

3. Создание пользователя-заказчика

`POST /api/users/create`

```json
{
  "login": "customer1",
  "password": "kachow1337",
  "role": "Customer",
  "customerId": "<customerId>"
}
```

Ожидаемый результат: `200 OK`.

4. Создание товаров

`POST /api/items/create`

```json
{
  "code": "12-3456-AB78",
  "name": "Клавиатура",
  "price": 2500,
  "category": "Electronics"
}
```

Ожидаемый результат: `200 OK`.

Из ответа сохранить `itemId1`.

`POST /api/items/create`

```json
{
  "code": "98-7654-CD12",
  "name": "Мышь",
  "price": 1200,
  "category": "Electronics"
}
```

Ожидаемый результат: `200 OK`.

Из ответа сохранить `itemId2`.

5. Авторизация заказчика

`POST /api/auth/login`

```json
{
  "login": "customer1",
  "password": "kachow1337"
}
```

Ожидаемый результат: `200 OK`.

Из ответа сохранить `accessToken` и заново авторизоваться в Swagger уже под пользователем-заказчиком.

6. Просмотр каталога товаров заказчиком

`POST /api/items/list`

```json
{
  "pageNumber": 1,
  "pageSize": 20
}
```

Ожидаемый результат: `200 OK`.

7. Создание заказа заказчиком

`POST /api/orders/create`

```json
{
  "items": [
    {
      "itemId": "<itemId1>",
      "count": 2
    },
    {
      "itemId": "<itemId2>",
      "count": 1
    }
  ]
}
```

Ожидаемый результат: `200 OK`.

Из ответа сохранить `orderId` и `orderNumber`.

8. Просмотр своих заказов заказчиком

`POST /api/orders/my-list`

```json
{
  "pageNumber": 1,
  "pageSize": 20,
  "status": null
}
```

Ожидаемый результат: `200 OK`.

9. Просмотр своих заказов с фильтром по статусу

`POST /api/orders/my-list`

```json
{
  "pageNumber": 1,
  "pageSize": 20,
  "status": "New"
}
```

Ожидаемый результат: `200 OK`.

10. Получение заказа по ID

`POST /api/orders/get`

```json
{
  "id": "<orderId>"
}
```

Ожидаемый результат: `200 OK`.

11. Подтверждение заказа менеджером

Снова авторизоваться под менеджером.

`POST /api/auth/login`

```json
{
  "login": "ja_zoomer",
  "password": "1q2w3e4r5t"
}
```

После авторизации выполнить запрос подтверждения заказа.

`POST /api/orders/confirm`

```json
{
  "id": "<orderId>",
  "shipmentDate": "2026-06-10T12:00:00Z"
}
```

Ожидаемый результат: `200 OK`.

Статус заказа должен измениться на `InProgress`.

12. Завершение заказа менеджером

`POST /api/orders/complete`

```json
{
  "id": "<orderId>"
}
```

Ожидаемый результат: `200 OK`.

Статус заказа должен измениться на `Completed`.

### Негативные тест-кейсы

1. Неверный логин

`POST /api/auth/login`

```json
{
  "login": "wrong",
  "password": "wrong"
}
```

Ожидаемый результат: `401 Unauthorized`.

2. Создание заказчика с дублирующимся кодом

`POST /api/customers/create`

```json
{
  "name": "ООО Дубликат",
  "code": "1234-2026",
  "address": "Казань, ул. Дубликатная, 2",
  "discount": 5
}
```

Ожидаемый результат: `409 Conflict`.

3. Создание заказчика с некорректной скидкой

`POST /api/customers/create`

```json
{
  "name": "ООО Большая Скидка",
  "code": "9999-2026",
  "address": "Адрес",
  "discount": 150
}
```

Ожидаемый результат: `400 Bad Request`.

4. Создание пользователя-заказчика без `customerId`

`POST /api/users/create`

```json
{
  "login": "brokenCustomer",
  "password": "kachow1337",
  "role": "Customer",
  "customerId": null
}
```

Ожидаемый результат: `400 Bad Request`.

5. Создание пользователя с дублирующимся логином

`POST /api/users/create`

```json
{
  "login": "customer1",
  "password": "kachow1337",
  "role": "Customer",
  "customerId": "<customerId>"
}
```

Ожидаемый результат: `409 Conflict`.

6. Создание товара с некорректным кодом

Формат кода товара по ТЗ: `XX-XXXX-YYXX`, где `X` - цифра, `Y` - заглавная английская буква.

`POST /api/items/create`

```json
{
  "code": "12-3456-ABCD",
  "name": "Неверный товар",
  "price": 1000,
  "category": "Electronics"
}
```

Ожидаемый результат: `400 Bad Request`.

7. Создание товара с нулевой ценой

`POST /api/items/create`

```json
{
  "code": "11-1111-AA11",
  "name": "Бесплатный товар",
  "price": 0,
  "category": "Electronics"
}
```

Ожидаемый результат: `400 Bad Request`.

8. Создание товара с дублирующимся кодом

`POST /api/items/create`

```json
{
  "code": "12-3456-AB78",
  "name": "Дубликат клавиатуры",
  "price": 3000,
  "category": "Electronics"
}
```

Ожидаемый результат: `409 Conflict`.

9. Создание заказа без товаров

Авторизоваться под пользователем-заказчиком.

`POST /api/orders/create`

```json
{
  "items": []
}
```

Ожидаемый результат: `400 Bad Request`.

10. Создание заказа с количеством товара `0`

`POST /api/orders/create`

```json
{
  "items": [
    {
      "itemId": "<itemId1>",
      "count": 0
    }
  ]
}
```

Ожидаемый результат: `400 Bad Request`.

11. Создание заказа с несуществующим товаром

`POST /api/orders/create`

```json
{
  "items": [
    {
      "itemId": "00000000-0000-0000-0000-000000000001",
      "count": 1
    }
  ]
}
```

Ожидаемый результат: `404 Not Found`.

12. Повторное подтверждение заказа

Авторизоваться под менеджером.

`POST /api/orders/confirm`

```json
{
  "id": "<orderId>",
  "shipmentDate": "2026-06-11T12:00:00Z"
}
```

Ожидаемый результат: `409 Conflict`.

13. Повторное завершение заказа

`POST /api/orders/complete`

```json
{
  "id": "<orderId>"
}
```

Ожидаемый результат: `409 Conflict`.

### Проверка ролей и доступа

1. Запрос без токена

Очистить авторизацию в Swagger.

`POST /api/items/list`

```json
{
  "pageNumber": 1,
  "pageSize": 20
}
```

Ожидаемый результат: `401 Unauthorized`.

2. Заказчик пытается создать товар

Авторизоваться под пользователем-заказчиком.

`POST /api/items/create`

```json
{
  "code": "33-3333-CC33",
  "name": "Запрещённый товар",
  "price": 1000,
  "category": "Electronics"
}
```

Ожидаемый результат: `403 Forbidden`.

3. Менеджер пытается создать заказ

Авторизоваться под менеджером.

`POST /api/orders/create`

```json
{
  "items": [
    {
      "itemId": "<itemId1>",
      "count": 1
    }
  ]
}
```

Ожидаемый результат: `403 Forbidden`.

4. Заказчик пытается получить список всех заказов

Авторизоваться под пользователем-заказчиком.

`POST /api/orders/list`

```json
{
  "pageNumber": 1,
  "pageSize": 20
}
```

Ожидаемый результат: `403 Forbidden`.

### Проверка удаления

1. Заказчик удаляет новый заказ

Создать отдельный новый заказ и сохранить его ID как `newOrderId`.

`POST /api/orders/delete`

```json
{
  "id": "<newOrderId>"
}
```

Ожидаемый результат: `204 No Content`.

2. Заказчик пытается удалить завершённый заказ

`POST /api/orders/delete`

```json
{
  "id": "<orderId>"
}
```

Ожидаемый результат: `409 Conflict`.

3. Менеджер пытается удалить товар, который уже используется в заказе

Авторизоваться под менеджером.

`POST /api/items/delete`

```json
{
  "id": "<itemId1>"
}
```

Ожидаемый результат: `409 Conflict`.

4. Менеджер удаляет неиспользуемый товар

Сначала создать отдельный товар.

`POST /api/items/create`

```json
{
  "code": "44-4444-DD44",
  "name": "Временный товар",
  "price": 500,
  "category": "Temp"
}
```

Сохранить `tempItemId`.

Затем удалить товар.

`POST /api/items/delete`

```json
{
  "id": "<tempItemId>"
}
```

Ожидаемый результат: `204 No Content`.

5. Менеджер пытается удалить заказчика, к которому привязан пользователь

Авторизоваться под менеджером.

`POST /api/customers/delete`

```json
{
  "id": "<customerId>"
}
```

Ожидаемый результат: `409 Conflict`.

### Минимальный зачётный сценарий

Для быстрой проверки достаточно выполнить:

1. Авторизоваться под менеджером.
2. Создать заказчика.
3. Создать пользователя-заказчика.
4. Создать два товара.
5. Авторизоваться под пользователем-заказчиком.
6. Получить список товаров.
7. Создать заказ.
8. Получить список своих заказов.
9. Авторизоваться под менеджером.
10. Получить список всех заказов.
11. Подтвердить заказ.
12. Завершить заказ.
13. Проверить, что заказчик не может создать товар - ожидается `403 Forbidden`.
14. Проверить, что нельзя создать товар с дублирующимся кодом - ожидается `409 Conflict`.
15. Проверить, что нельзя создать товар с некорректным кодом - ожидается `400 Bad Request`.
