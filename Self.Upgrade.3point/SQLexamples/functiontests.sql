--Простая скалярная функция
--Создадим функцию, которая вычисляет квадрат числа.

CREATE FUNCTION square(num INTEGER) RETURNS INTEGER AS $$
BEGIN
    RETURN num * num;
END;
$$ LANGUAGE plpgsql;

--Использование:
SELECT square(5); -- выведит число 25

----------------------------------------------------------------------------------------
--Функция с обработкой строк
CREATE FUNCTION full_name(first_name TEXT, last_name TEXT) RETURNS TEXT AS $$
BEGIN
    RETURN CONCAT(first_name, ' ', last_name);
END;
$$ LANGUAGE plpgsql;

--Использование:
SELECT full_name('Иван', 'Петров'); -- выведит 'Иван Петров'

----------------------------------------------------------------------------------------
--Табличная функция
CREATE FUNCTION get_users_older_than(min_age INTEGER) 
RETURNS TABLE (id INTEGER, name TEXT, age INTEGER) AS $$
BEGIN
    RETURN QUERY 
    SELECT u.id, u.name, u.age 
    FROM users u 
    WHERE u.age > min_age;
END;
$$ LANGUAGE plpgsql;

--Использование:
SELECT * FROM get_users_older_than(25);


--Когда использовать функции

--Для повторяющейся логики, чтобы не дублировать код в запросах.
--Для сложных вычислений или обработки данных.
--Для инкапсуляции бизнес-логики (например, проверки перед обновлением данных).
--Для возврата сложных наборов данных (табличные функции).
