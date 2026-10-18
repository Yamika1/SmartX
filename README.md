Smart-X is a IoT dashboard that monitors and manages connected devices. The project consists of two solutions,
which includes a mvc application or web application

This project implements Part 2, with the real-time command controller, where it connects to the existing
Part 1 sensor-registration and API. It provides a dashboard for viewing registered devices and readings,
processing queued telemetry, handling priority commands and recording manual commands.

In this assignment I aimed to connect the Part 2 dashboard to ASP.NET Web API by importing registered 
sensors readings. Queue telemetry for processing via the API, generate priority alerts based on threshold
conditions, and record manual commands with support for command-history undo.

Part 2, lets you import sensors from the table in part one, of all the entries that are created there. To test the priority alerts, you first add an entry to the sensor's tables, 
then add it to the device data table but selecting the sensor you created or imported from part one, and then it will be displayed in the processing controller.

The dashboard and APU demonstrate the processing workflow using a database and in-memory processing structures.

