using System;
using System.Collections.Generic;
using UnityEngine;

public class BurgerChecker : MonoBehaviour
{
    void Start()
    {
        string result;

        bool ok = TryGetBurger("сыр", "кетчуп", "котлета", "огурец", out result);
        Debug.Log($"Чизбургер? {ok}. Результат: {result}");

        ok = TryGetBurger("специальный соус", "булочка с кунжутом", "две котлеты", "", out result);
        Debug.Log($"Биг мак? {ok}. Результат: {result}");

        ok = TryGetBurger("огурцы", "салат", "лук", "помидор", out result);
        Debug.Log($"Неизвестный бургер? {ok}. Результат: {result}");
    }

    public bool TryGetBurger(string a, string b, string c, string d, out string burger)
    {
        string[] input = { a, b, c, d };

        string[] cheeseburger = { "сыр", "кетчуп", "котлета", "огурец" };
        string[] bigMac = { "специальный соус", "булочка с кунжутом", "две котлеты" };

        if (IsFullMatch(input, cheeseburger))
        {
            burger = "чизбургер";
            return true;
        }

        if (IsFullMatch(input, bigMac))
        {
            burger = "биг мак";
            return true;
        }

        burger = "неизвестный бургер";
        return false;
    }

    private bool IsFullMatch(string[] input, string[] recipe)
    {
        List<string> filteredInput = new List<string>();

        foreach (string item in input)
        {
            if (!string.IsNullOrEmpty(item))
                filteredInput.Add(item);
        }

        if (filteredInput.Count != recipe.Length)
            return false;

        foreach (string need in recipe)
        {
            bool found = false;

            foreach (string got in filteredInput)
            {
                if (string.Equals(got, need, StringComparison.Ordinal))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
                return false;
        }

        return true;
    }
}