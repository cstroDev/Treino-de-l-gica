print("Informe a cor do semáforo e se os carros estão parados:")
cor_semaforo = input()
carros_parados = input()

pode_atravessar = cor_semaforo == "Verde" and carros_parados == "Sim"

print(f"Pode atravessar? {pode_atravessar}")