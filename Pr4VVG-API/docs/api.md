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
PasswordHash: str // не специфицировано FIXME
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
