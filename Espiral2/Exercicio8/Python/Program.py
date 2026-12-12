print("Informe a quantidade de cada tamanho do açaí e o valor do cupom, se houver:")
qtd_pequeno = int(input())
qtd_medio = int(input())
qtd_grande = int(input())
cupom = float(input())

valor_acai = qtd_pequeno * 13.5 + qtd_medio * 15 + qtd_grande * 17.5
total = valor_acai - (cupom / 100 * valor_acai)

print(f"Total à pagar é R$ {total:.2f}")