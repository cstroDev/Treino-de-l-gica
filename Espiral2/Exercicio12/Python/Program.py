print("Informe a base e altura de dois retângulos:")
base_retangulo1 = float(input())
altura_retangulo1 = float(input())
base_retangulo2 = float(input())
altura_retangulo2 = float(input())

area_retangulo1 = base_retangulo1 * altura_retangulo1
area_retangulo2 = base_retangulo2 * altura_retangulo2

print(f"O primeiro retângulo possui área {area_retangulo1}.\nO segundo retângulo possui área {area_retangulo2}.\nEles são iguais? {area_retangulo1 == area_retangulo2}")