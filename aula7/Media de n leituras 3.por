programa {
  funcao inicio() {
  
inteiro n, i, acima
real temperatura, soma, media
escreva("Quantas leituras? ")
leia(n)
soma = 0
acima = 0
para (i = 1; i <= n; i++) {
escreva("Leitura ", i, ": ")
leia(temperatura)
se (temperatura > 26){
  acima = acima + 1
  }
soma = soma + temperatura
}
media = soma / n
escreva("Temperatura media: ", media, "\n")
escreva ("Leituras acima de 26: ",acima)
}
}
      
      

      
    
      
    