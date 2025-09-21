def ejer1():
    import math 
    nota = int(input("Ingrese una nota (0 - 20"))
    if nota < 0 or nota > 20:
        print("Error: La nota debe estar entre 0 y 20.")
    else:
        match nota:
            case n if 0 <= n <= 10:
                print("Desaprobado")
            case n if 11 <= n <= 13:
                print("Regular")
            case n if 14 <= n <= 17:
                print("Bueno")
            case n if 18 <= n <= 20:
                print("Excelente")
        if nota >= 14 and nota % 2==0:
            print("Buen desempeño con nota par")
        if nota % 2 != 0 or nota < 11:
            print("Necesita reforzar")

    raiz = math.sqrt(nota)
    cubo = pow(nota,3)
    
    print(f"La raiz cuadrada de la nota es:", raiz)
    print(f"La potencia al cubo de la nota es:", cubo)
