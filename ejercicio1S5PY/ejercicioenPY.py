precio = float(input("Ingrese el precio del producto:s/ "))
codigo = int(input("Ingrese el codigo de descuento: "))
descuento = 0 
match codigo:
    case 1: descuento = 0.10
    case 2: descuento = 0.15
    case 3: descuento = 0.20
    case _: descuento = 0
if precio > 500: 
    descuento = 0.05
preciofinal = precio - (precio*descuento)
print ("El precio final es: s/ ", preciofinal)

