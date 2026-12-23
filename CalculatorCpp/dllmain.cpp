#include "pch.h"

extern "C" __declspec(dllexport)
double Calculate(double a, double b, char op)
{
    if (op == '+')
        return a + b;

    if (op == '-')
        return a - b;

    if (op == '*')
        return a * b;

    if (op == '/' && b != 0)
        return a / b;

    return 0;
}