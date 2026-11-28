# Спецификация API

## Список некоторых структур

* Product
* Review
* User
* Order
* CartLine
* OrderLine
* PickupPoint
* Category

Из отсутствия поля не следует его равенство null.

Ниже используется система типов JSON.

### Product

```
Id: int
Name: str
Price: string // decimal(18,2)
Description: string?
Category: Category
ImagePath: str
StockQuantity: int
ItemsPerPackage?: int
IsAvailable: bool
AverageRating: float
RatingsCount: int
Reviews: list[Review]
```

### Review

```
Id: int
User: User
Rating: int
Comment: str?
CreatedAt: str // строго не сказано, каким должен быть формат, лишь бы парсилось (допустим ISO 8601)
// IsDeleted нет, потому что администратор не может восстанавливать удалённые отзывы, а обычному пользователю они так и так не видны
```

### User

```
Id: int
Login: str
Role: str
CreatedAt: str // см. выше
```

### Order

```
Id: int
User: User
CreatedAt: str // см. выше
TotalPrice: str // см. выше
DeliveryMethod: str
DeliveryAddress: str?
PickupPoint: PickupPoint?
Status: str
Products: list[OrderLine]
```

### CartLine

```
Product: Product
Count: int
```

### OrderLine

```
Product: Product
Count: int
Price: str // см. выше
```

### PickupPoint

```
Id: int
Name: str
Address: str
IsActive: bool // Передаётся, так как админ может вернуть к жизни
```

### Category

```
Id: int
Name: str
```

// Ввести отдельную сущность для категорий пришлось из-за требования о возможности изменения категорий (т.е. переименования)


## Список ручек

Многие запросы могут возвращать 400, 401 и 403, поэтому дальше это явно указывается не всегда. Если пользователь не аутентифицирован вообще, то возвращается 401, а если аутентифицирован, но не авторизован (недостаточно прав), то 403.

### Пользователи

#### POST `/api/user/register`

Это регистрация!

Запрос:

```
UserLoginRegister // Название такое, потому что структура одна и та же для входа и регистрации
	Login: str
	Password: str
```

Ответы:
* 400 -- Либо логин занят
* 201 -- Успешная регистрация, результат: UserLoginAnswer(Token: str)

#### POST `/api/user/login`

Запрос:

```
UserLoginRegister
	Login: str
	Password: str
```

Ответы:
* 403 -- Неверный логин или пароль
* 201 -- Успешный вход, результат: UserLoginAnswer(Token: str)

#### GET `/api/user/me`

Только в контексте пользователя

Ответы:
* 401 -- Пользователь не аутентифицирован (нет данных аутентификации)
* 200 -- Результат: User


### Перечисления

#### GET `/api/role`, GET `/api/order_status`

GET `/api/role` только для администратора (чтобы не раскрывать внутреннюю структуру посторонним).

Ответы:
* 200 -- Результат: list[str]
* 401 -- Пользователь не аутентифицирован (только `/api/role`)
* 403 -- Недостаточно прав (только `/api/role`)


### Товары

#### GET `/api/product`

GET-параметры:

* ?name_contains -- Если задано, то возвращает только товары, имя которых содержит эту подстроку
* ?price_ge (decimal) -- Если задано, то возвращает товары, стоимость которых не меньше указанной
* ?price_le (decimal) -- Если задано, то возвращает товары, стоимость которых не больше указанной
* ?category (int) -- Если задано, то возвращает товары только этой категории
* ?all (bool) -- Если задано, то отображает в том числе товары, которые рядовой покупатель видеть не должен. Только для админов.

Ответы:
* 200 -- Результат: list[Product]

#### GET `/api/product/<id>`

Ответы:
* 200 -- Результат: Product
* 404

#### POST `/api/product`

Создаёт товар, доступно только админу.

Запрос:

```
ProductNew
	Name: str
	Price: string // decimal(18,2)
	Description: string?
	Category: int
	ImagePath: str
	ItemsPerPackage?: int
```

Ответы:
* 201 -- Результат: Product

#### PATCH `/api/product/<id>`

Изменяет произвольное число полей товара, доступно только админу.

Запрос:

```
ProductPatch
	?Name: str
	?Price: string // decimal(18,2)
	?Description: string?
	?Category: int
	?ImagePath: str
	?StockQuantity: int
	?ItemsPerPackage?: int
	?IsAvailable: bool
```

Ответы:
* 200 -- Результат: Product


### Заказы

#### GET `/api/order`

GET-параметры:
* ?user (int) -- Если задано, то возвращает только заказы этого пользователя.

Пользователь обязан указывать параметр user, который равен его айди. Администратору доступно всё, гостю ничего.

Ответы:
* 200 -- Результат: list[Order]
* 400, 401, 403

#### GET `/api/order/<id>`

Админу доступен любой заказ. Пользователю доступны только свои заказы. Гостю ничего не доступно. 

Ответ:
* 200 -- Результат: Order
* 400, 401, 403, 404

#### POST `/api/order`

Только для зарегистрированных.

Запрос:

```
OrderNew
	FromCart: bool
	Products: list[CartLine]
	DeliveryMethod: str
	DeliveryAddress: str?
	PickupPoint: int?
```

Если задан FromCart, то Products должен быть пустым, а если не задан, то непустым, иначе 400.

Если задан FromCart, список товаров берётся из корзины пользователя (которая не должна быть пустой, иначе 400); содержимое корзины при успешном создании заказа опустошается.

DeliveryMethod должен быть доступен для заказа. DeliveryAddress и PickupPoint должны соответствовать DeliveryMethod, иначе 400.

Ответы:
* 201 -- Результат: Order
* 400, 401

#### PATCH `/api/order/<id>`

Только для админа.

Запрос:

```
OrderPatch
	?Status: str // Поле может отсутствовать, так как, возможно, в будущем увеличится число полей, которые можно будет менять.
```

Ответ:
* 200 -- Результат: Order
* 400, 401, 403, 404

### Отзывы

#### POST `/api/review`

Только для зарегистрированных.

Запрос:

```
ReviewNew
	Product: int
	Rating: int
	Comment: str?
```

Ответ:
* 201 -- Результат: Review
* 400, 401


#### DELETE `/api/review/<id>`

Только для админа.

Ответ:
* 204
* 400, 401, 403, 404

### ПВЗ

#### GET `/api/pickup_point`

Ответ:
* 200 -- Результат: list[PickupPoint]

#### POST `/api/pickup_point`

Только для админа.

Запрос:

```
PickupPointNew
	Name: str
	Address: str
```

Ответ:
* 201 -- Результат: PickupPoint
* 400, 401, 403

#### PATCH `/api/pickup_point/<id>`

Только для админа.

Запрос:

```
PickupPointPatch
	?Name: str
	?Address: str
	?IsActive: bool
```

Ответ:
* 200 -- Результат: PickupPoint
* 400, 401, 403, 404

### Категории

#### GET `/api/category`

Ответ:
* 200 -- Результат: list[Category]

#### POST `/api/category`

Только для админа.

Запрос:

```
CategoryNew
	Name: str
```

Ответ:
* 200 -- Результат: Category
* 400, 401, 403

#### PATCH `/api/category/<id>`

Только для админа.

Запрос:

```
CategoryPatch
	name: str
```

Ответ:
* 200 -- Результат: Category
* 400, 401, 403, 404

### Избранное

Админ может работать с избранным любого пользователя, пользователь может работать только со своим избранным, гость не может работать ни с чем.

#### GET `/api/user/<user-id>/favorite`

Ответ:
* 200 -- Результат: list[Product]
* 400, 401, 403, 404

#### POST `/api/user/<user-id>/favorite`

Здесь используется POST, а не PATCH, потому что здесь создаётся ресурс по пути `/api/user/<user-id>/favorite/<product-id>` (можно и PATCH, правильного ответа, наверное, нет) 

Запрос:

```
FavoriteNew
	Product: int
```

Ответ:
* 204
* 400, 401, 403, 404

#### DELETE `/api/user/<user-id>/favorite/<product-id>`

Ответ:
* 204
* 400, 401, 403, 404

### Корзина

Админ может работать с корзиной любого пользователя, пользователь может работать только со своей корзиной, гость не может работать ни с чем.

#### GET `/api/user/<user-id>/cart`

Ответ:
* 200 -- Результат: list[CartLine]
* 400, 401, 403, 404

#### PUT `/api/user/<user-id>/cart/<product-id>`

Запрос:

```
CartLineNew
	Count: int
```

Ответ:
* 204
* 400, 401, 403, 404

#### DELETE `/api/user/<user-id>/cart/<product-id>`

Ответ:
* 204
* 400, 401, 403, 404
