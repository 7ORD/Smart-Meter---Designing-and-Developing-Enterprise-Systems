# Designing and Developing Enterprise Systems - Smart Meter

Jordan Hoe, Araman Singh, Alyx Lace, Cameron Simmons

## Prerequisites

To build and run the server, [Docker](https://www.docker.com/) is required to be installed.

The application has been built as an [NSIS](https://nsis.sourceforge.io/Main_Page) installer - this is designed to be run on a Windows system.

## Setting up

1. Clone this repository
2. Create a file named `.env` in the `/DOCKER` directory with the following contents:
   
   `DOCKER/.env:`
   
   ``` dotenv
   SMARTMETER_MQTT_PASSWORD=server2026
   ```
3. Create a file named `passwords` in the `/DOCKER/mosquitto/config` directory with the following contents:

   `DOCKER/mosquitto/config/passwords:`

   ``` dotenv
   meter-001:$7$101$9OMJCDJBBIDVmQ+E$x2MUWoHSVRot0giJwvrnY5bWYWd5kDjQgtaGQjdsCksHSKt9sALJpqK7Cb74NJgVy1m4uUB80WPa3455vXw1ng==
   meter-002:$7$101$l91eX0uPvDXVvWtU$S9nziUeT3SR+Hk5nZwhIDSzLTbbmL2BNIi9Ty1O6PG8T3TtrJrQSLbJu0BDs6FKr5WLSwYjvsdJ/y3iUYGQkpQ==
   meter-003:$7$101$XHhFlZul1tO0trhi$QBrt99ZMDKlENFgx36R5hP8mJEbnDgOgjgPjXauEFjdsOdKdrwlDindnBiq+GqqKrUQDnCyByE2DF+XBTwccIA==
   meter-004:$7$101$CkhtekocDPRcPaud$2iZz98FfNWkvut2hNuhyGEUjogLN+5/L68ouSp5FBKIsJqIDpwsx4RYFuvhoa8adClFLe134Cv75mi6jCfwq7g==
   meter-005:$7$101$0a2e9Ua2DIV01UT2$typFyBaGRfbBxOZyVQ47MoG6T8gkGixB+m+IAZeAncWpPhWL1zqyiymQsVZMAI9BRl8+/ynQcRdaeq8pAk27LQ==
   meter-006:$7$101$ba+0XFtiLi2ehkOi$Ejb4HNAv7l1M3jlREnEP/q+om/VfkA3zHuXKlTWdb/aJB7xSOVtREDRn1vxxd3qhUxbq0D9zaGWWvSjnAUcjPQ==
   meter-007:$7$101$Z6Kcw5EA21u5Sf7K$feomi5Zh0FlGrI1JSgH+18XR+xSpsHqQ1zsqApX0AniB7bSqo/R4UyjryXSc/AkNMygvzILrNwXAGeD0Cuu5MA==
   meter-008:$7$101$JlMCn2l/GuIDVeKz$qCVIi/bxeyNcSB8nuaH0sftijnsKgwj2JKipkOhJrh7aPTTNAYRQCNT4f1a6rbKYa6s3E3Z3Ayfa0FZzz6DppQ==
   meter-009:$7$101$BlWdJIPxI/eKC0dl$IIUN2UNkqq4aK+6J67TVqzVEJqlz1lP4vFj2FvNsvr5RYB4aLmD5h6j/1YBvNE04t3ymec/l6pYariUgc9k9nQ==
   meter-010:$7$101$rxO4OhG+Love9dsH$divwMdCXu4/UAdy5fXY2EhHioQX2jMRvb0Zb08Mmmq9Bql9Ea4uoQl3c/8hU2GosRwl5omFsnD6Cwz5nP3SaSw==
   meter-011:$7$101$RLrl686gVSlfgcDS$tag6DokEKt3jLE98tQELReHRsEkl1rfPPV5gPUTJz74Lebs3dQV+oy7HWA2KRQRRz5Y1J6kRRKxLKvk7GC+bIw==
   meter-012:$7$101$Jme97LT8D8HlyGWn$LwKoR3iB0Tc+9XCzv8ls/cG8rFjOFUtHIzVaFICkJmNQti73AN1EmToDRA2zHlIndfFORGypnXY4CFt3PUK+CQ==
   smartmeter-server:$7$101$C83/qfa0FNUT1ePA$3N/qtjStHZcDjAL2W70jND+ix3xxXvJqhDrRfgG+kRLSnwa0DS1cO3aepDqPYm5CluXwLlVN6WCURaxUpx/LyQ==
   ```
4. From the `/DOCKER` directory - run the following command:
   ```bash
   docker compose up -d --build
   ```
5. Ensure that the Docker containers are running using the following command:
   ```bash
   docker ps
   ```
   You should see 2 containers running - `server`, and `mosquitto`.
6. Install the client - in the root of the repository, run the `Smart Meter_1.1.0_x64-setup.exe` executable, and follow the installation steps.
7. Run the client - After installation is complete, run the `Smart Meter` application.

## Login Credentials

You can login to the application using any of the following ID/Passcode combinations:

| **Client ID** | **Passcode** |
|---------------|--------------|
| meter-001     | 202601       |
| meter-002     | 202602       |
| meter-003     | 202603       |
| meter-004     | 202604       |
| meter-005     | 202605       |
| meter-006     | 202606       |
| meter-007     | 202607       |
| meter-008     | 202608       |
| meter-009     | 202609       |
| meter-010     | 202610       |
| meter-011     | 202611       |
| meter-012     | 202612       |

## Disclaimer

Please note that the `passwords` and `.env` files are included in the README for **DEMONSTRATION PURPOSES ONLY** - These would **NOT** be committed in a real product, as they contain sensitive information. For more information, see branch [36-as-securing-broker-with-meter-logins](https://github.com/7ORD/Smart-Meter---Designing-and-Developing-Enterprise-Systems/tree/36-as-securing-broker-with-meter-logins)
