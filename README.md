# **Vueling Sky Walker - On Boarding Passengers**

Trabajas como desarrollador de software para Vueling Sky Walker, y tu responsable, te solicita que diseñes e implementes una aplicación backend para ayudar a la tripulación de tierra del aeropuerto.

La aplicación debe devolver la siguiente información:
- Un Diccionario con todos los pasajeros embarcados en cada vuelo de cada día e indicando si tienen maleta de mano (Max: 10kg).

*Response example:*
```json
{
  [
    "2023-05-01":{
      "flightId":"FL123",
      "departure":"New York",
      "passengers":[
        {
          "name":"Juan",
          "surname":"Pérez",
          "haveHandBag": true //calculado del peso
        }
      ]
    },
    {...}
  ]
}
```
- La suma total de pasajeros y equipaje embarcado de todos los vuelos por día.

*Response example:*
```json
{
  [
    {
      "flightId":"FL123",
      "flightDate": "2023-05-01T08:00:00.000Z",
      "totalPassengers":12,
      "totalBaggages":16 //suma de piezas por pasajero
    },
    {...}
  ]
}
```
- La media de kilogramos con dos decimales (pasajeros y equipaje) por número de vuelo.

*Response example:*
```json
{
  [
    {
      "flightId":"FL123",
      "totalWeight":144.45
    },
    {...}
  ]
}
```

Recursos a utilizar:
- Pasajeros: https://otd-exams-data.vueling.app/vueling-skywalker/passengers.json
- Equipaje por pasajero: https://otd-exams-data.vueling.app/vueling-skywalker/baggage.json
- Vuelos: https://otd-exams-data.vueling.app/vueling-skywalker/flights.json

## **Requisitos**
Cómo el proceso de información del peso (último endpoint) es crítico necesitamos tener un plan de contigencia o plan B en el caso que no tengamos disponible la información desde los puntos de acceso de datos.

Por ello, la aplicación deberá persistir la respuesta cada vez que la obtengamos (eliminando y volviendo a insertar los nuevos datos).

## **TIPS** 
* Estamos tratando con decimales, intenta no utilizar números con coma flotante.
* Después de cada cálculo, el resultado debe ser redondeado a dos decimales.
* Como podéis observar,los pasajeros embarcan en vuelos y tienen un equipaje.
* La persistencia de datos es preferible que sea en base de datos, puede usarse entity en memoria.
	
## **Como pistas te decimos lo que nos gustaría llegar a encontrar**
* Ver que arquitectura de Software aplicas.
* Ver como aplicas SOLID.
* Ver como controlas los errores.
* Ver si usas un correcto naming-convention y consistente.
* Ver como cubres el código con UnitTests.
	

 **Por favor, una vez finalizada la prueba simplemente sube los cambios a la rama master (git commit, git push ...). ten en cuenta que una vez finalizado el examen no tendrás acceso al repo, no te olvides de subir tu código.**