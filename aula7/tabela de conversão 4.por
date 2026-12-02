programa {
    funcao inicio() {
        inteiro celsius
        real fahrenheit

        para (celsius = 0; celsius <= 100; celsius = celsius + 10) {
            fahrenheit = (celsius * 9.0 / 5.0) + 32

            escreva(celsius, " C = ", fahrenheit, " F\n")
        }
    }
}
    
  
