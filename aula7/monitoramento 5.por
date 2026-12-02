programa {
  funcao inicio() {
real temperatura
inteiro total
total = 0 

escreva("Temperatura (0 para sair): ")
leia(temperatura)
enquanto (temperatura != 0) {
se (temperatura > 26) {
escreva("Quente\n")
 } senao se (temperatura < 18) {
escreva("Frio\n")
} senao {
escreva("confortavel\n")
}
total = total + 1

escreva("Temperatura (0 para sair): ")
leia(temperatura)
}
escreva("total de leituras: ", total)
  }
}
    
  