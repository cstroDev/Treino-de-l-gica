print("Informe a capacidade do tanque (em litros), a quantidade atual de combustível (em litros):")
capacidade_tanque = float(input())
qtd_atual_combustivel = float(input())

precisa_reabastecer = (capacidade_tanque / 4) >= qtd_atual_combustivel

print(f"Carro precisa ser reabastecido? {precisa_reabastecer}")