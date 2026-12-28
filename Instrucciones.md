# Examen Desarrollador .NET - Master Loyalty Group

Tienda en línea con administración de tiendas, artículos y clientes, inicio de sesión y carrito de compras.

## El proyecto

El proyecto se divide en 4 capas como se solicita el examen
Bussiness, Data y Entitys. En el Back expongo los endpoints de la API para conectarlo con el Front.

Para iniciar el proyecto debes tener instalado Docker y ejecutar lo siguiente:

```bash
docker compose up -d --build
```

Esto levantará la base de datos y la api del backend para que puedan ser consumidos los endpoints.

El proyecto cuenta con una carpeta Front construida en Angular 11.
Consume los endpoints que pone a disposición el Backend para las acciones solicitadas de la tienda (CRUD).
Para iniciar el proyecto debes ejecutar lo siguiente:
_Requieres node versión 16_
Se recomienda usar el manejador de paquetes de node (nvm)

```bash
npm i
```

```bash
npm run start
```

Para iniciar sesión como adminsitrador:
Link: http://localhost:4200/
USER: admin@loyaltystore.local
PWD: Password123

Para iniciar sesión en la base de datos requieres lo siguiente:
Conexión: localhost:1433
BD: LoyaltyStore
USER: sa
PWD: Password123

- Alevi Rodriguez
  Contactame: https://wa.me/message/BM5CGWZG5BNEF1
