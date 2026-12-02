
    programa {
    funcao inicio() {
        real temperatura, maior = 0.0, menor = 0.0
        inteiro total = 0
 
        escreva("Temperatura (0 para sair): ")
        leia(temperatura)
 
        se (temperatura != 0) {
            maior = temperatura
            menor = temperatura
        }
 
        enquanto (temperatura != 0) {
 
            se (temperatura > 26) {
                escreva("Quente\n")
            } senao se (temperatura < 18) {
                escreva("Frio\n")
            } senao {
                escreva("Confortavel\n")
            }
 
            se (temperatura > maior) {
                maior = temperatura
            }
 
            se (temperatura < menor) {
                menor = temperatura
            }
 
            total = total + 1
 
            escreva("Temperatura (0 para sair): ")
            leia(temperatura)
        }
 
        // Resultados após o encerramento do laço
        escreva("Total de leituras: ", total, "\n")
 
        se (total > 0) {
            escreva("Maior temperatura: ", maior, "\n")
            escreva("Menor temperatura: ", menor, "\n")
        }
    }
}

  