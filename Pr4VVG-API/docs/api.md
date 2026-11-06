# Спецификация API

## Список структур

* Product
* Review
* User
* Order
* PickupPoint

Схема совпадает со схемой соответствующих таблиц в базе данных, но все внешние ключи разыменовываются, в том числе при связях "многие ко многим" (но только в нужных случаях).

Ниже используется система типов JSON.

### Product

Id: int
Name: str
Price: string // decimal(18,2)
Description: string?
Category: str
ImagePath: str
StockQuantity: int
ItemsPerPackage: int
IsAvailable: bool
AverageRating: float
RatingsCount: int

### Review

Id: int
User: User
Rating: int
Comment: str
CreatedAt: str // строго не сказано, каким должен быть формат, лишь бы парсилось (допустим ISO 8601)
// IsDeleted нет, потому что администратор не может восстанавливать удалённые отзывы, а обычному пользователю они так и так не видны

### User

Id: int
Login: str
Role: str
CreatedAt: str // см. выше

### Order

Id: int
User: User
CreatedAt: str // см. выше
TotalPrice: str // см. выше
DeliveryMethod: str
DeliveryAddress: str?
PickupPoint: PickupPoint?
Status: str

### PickupPoint

Id: int
Name: str
Address: str
IsActive: bool // Передаётся, так как админ может вернуть к жизни


## Список ручек

Почти все запросы могут возвращать 400, поэтому дальше это явно не указывается.

### Пользователи

#### POST /api/user/register

Это регистрация!

Запрос: UserLoginRegister // Название такое, потому что структура одна и та же для входа и регистрации
	Login: str
	Password: str

Ответы:
* 400 -- Либо логин занят
* 201 -- Успешная регистрация, результат: UserLoginAnswer(Token: str)

#### POST /api/user/login

Запрос: UserLoginRegister
	Login: str
	Password: str

Ответы:
* 403 -- Неверный логин или пароль
* 201 -- Успешный вход, результат: UserLoginAnswer(Token: str)

#### GET /api/user/me

Только в контексте пользователя

Ответы:
* 403 -- Нет данных авторизации
* 200 -- Результат: User


### Перечисления

#### GET /api/category, GET /api/role, GET /api/order_status

GET /api/role только для администратора (чтобы не раскрывать внутреннюю структуру посторонним).

Ответы:
* 200 -- Результат: list[str]
* 403 -- Недостаточно прав (только /api/role)


### Каталог

#### GET /api/catalogue

TODO
