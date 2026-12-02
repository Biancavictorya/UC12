programa {
  funcao inicio() {

inteiro carga, leituras
leituras = 0

escreva ("carga inicial: ")
leia (carga)

enquanto (carga >= 7) {
carga = carga - 7
leituras = leituras +1

escreva("Carga restante:",carga, "%\n")
}
escreva("Total de leituras", leituras, "\n")
escreva("bateria restante: ", carga, "%")
}
}