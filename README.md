# Examen Desarrollador .NET - Master Loyalty Group

Tienda en línea con administración de tiendas, artículos y clientes, inicio de sesión y carrito de compras.

## El proyecto

El proyecto se divide en 4 capas como lo solicita el examen:
Bussiness, Data y Entitys. En el Back expongo los endpoints de la API para conectarlo con el Front.

Para iniciar el proyecto debes tener instalado Docker y ejecutar lo siguiente:

```bash
docker compose up -d --build
```

Esto levantará la base de datos, la API del backend y el Front, que queda disponible en http://localhost:4200/

El proyecto cuenta con una carpeta Front construida en Angular 11.
Consume los endpoints que pone a disposición el Backend para las acciones solicitadas de la tienda (CRUD).
Docker ya lo levanta. Si prefieres ejecutar el Front sin Docker, debes ejecutar lo siguiente:
_Requieres node versión 16_
Se recomienda usar el manejador de versiones de node (nvm)

```bash
docker compose stop front
cd Front
npm i
```

```bash
npm run start
```

Para iniciar sesión como administrador:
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
