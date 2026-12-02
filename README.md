# Лабораторная работа №3 — Git и ООП

## Описание
Проект демонстрирует работу с Git и инкапсуляцию на примере класса `Product` (магазин).

## Класс Product
Моделирует товар магазина для расчёта стоимости с учётом количества, скидки и НДС.

### Атрибуты
- `Name` (public) — название товара
- `_category` (protected) — категория
- `_price` (private) — цена за единицу
- `_stock` (private) — остаток на складе

### Инварианты
- price > 0
- stock >= 0
- category — непустая строка

### Методы
- `CalculateSubtotal(quantity)` — сумма без скидки
- `CalculateDiscount(quantity)` — скидка за количество (5–15%)
- `CalculateVat(quantity)` — НДС 20%
- `CalculateTotal(quantity)` — итоговая стоимость
- `Sell(quantity)` / `Restock(amount)` — продажа и пополнение склада
- `ApplyMarkdown(percent)` — уценка товара
- `DisplayInfo(quantity)` — вывод информации

## Формулы
- **Сумма** = цена × количество
- **Скидка**: от 5 шт. — 5%, от 10 шт. — 10%, от 20 шт. — 15%
- **НДС** = (сумма − скидка) × 20%
- **Итог** = сумма − скидка + НДС

## Запуск
```bash
dotnet restore
dotnet run
```
