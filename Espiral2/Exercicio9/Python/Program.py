print("Informe seu salário base, o bônus mensal em porcentagem e o total de descontos em reais:")
salario_base = float(input())
bonus_mensal = float(input())
desconto = float(input())

salario_liquido = salario_base + (bonus_mensal / 100 * salario_base) - desconto

print(f"Seu salário líquido é de R$ {salario_liquido:.2f}")