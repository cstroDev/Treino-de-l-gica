print("Informe o valor da compra e o valor do cupom:")
valor_compra = float(input())
valor_cupom = float(input())

valor_total = valor_compra - (valor_cupom / 100 * valor_compra)

print(f"Compra finalizada! O total é de R$ {valor_total}")