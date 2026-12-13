print("Informe o nome do livro, a quantidade de páginas e quantos segundos em média leva para ler uma página:")
nome_livro = input()
qtd_paginas = int(input())
segundos_por_pagina = int(input())

tempo_total = qtd_paginas * segundos_por_pagina / 3600

print(f"Você lerá {nome_livro} em {tempo_total:.2f} horas.")