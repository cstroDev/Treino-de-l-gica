print("Informe o valor total da compra e a quantidade de parcelas:")
total_compra = float(input())
qtd_parcelas = int(input())

valor_parcela = total_compra / qtd_parcelas

print(f"Sua compra de R$ {total_compra} em {qtd_parcelas}x de R$ {valor_parcela:.2f} foi concluída")
