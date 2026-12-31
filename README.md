# Sense Hat Server

* API server for Sense Hat
* Listens on all interfaces without authentication

```
curl -X POST http://raspberrypi:8080/play/red.dat
curl -X POST http://raspberrypi:8080/show -H "Content-Type: application/json" -d '[["FF0000", null, "00FF00"], ["0000FF"]]'
curl -X POST http://raspberrypi:8080/clear
curl -X POST http://raspberrypi:8080/cancel
```
