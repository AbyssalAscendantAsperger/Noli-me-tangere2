import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Pbpt",
    "WtgRzDEkEP3fffh+Lw==\",\"nonce\":\"CL0X3YyBkwtPxcZ8\",\"authTag\":\"HhztskhYnDZB323c",
    "xme3Wg==\",\"ciphertext\":\"/aoOxq+Izf2iqZD8jII53zKeByjy8xRItRH54BhozrTrho2+vZYr",
    "wufuNdVAMTswJcZReEVH/UtTKA7Pe64W9JrQbRzdimENIkUL3m7ou1P9/7UnEu6cs9jskaKE99v3",
    "1cy4UIqmC7fTtr+6cZ7PTYt7VrHabG+f8WqU5oRmGNPRQdF9mK8GSvsvUFJJnvfxH/JO2KwJ1yAE",
    "VYx+vUnALRS8jZIgxBjetpnEM4bOOi9JduZZuxz7cS+D7X8wLhc9inPq6YwyutjX9kHFbqYWpp1I",
    "rh3mcyNAiDCyznqFRqF8McE8uYIX+vVvKOXUaZsJQ8FRXr32H/Ib3s4ubB9hFR/8xbEWkpAS6DN2",
    "uMX25gzSEb7/PMFtvMT1L1L9CfZDclCrMlnuy583kDuu97L8pUVETPn+oNrpgehqAxdw5uyzhGrz",
    "po8L/u2KcRhOsrFj58ue93USThqktvghXzAXzy8z+zXdEFvpvyFPV/+xs6QgJbd99HhoAKPKFRmp",
    "4W37kRp9Z7KpAYpv4SwecTi+L3pJ5YQxEH520OsFxY5rQeu8sm+fJoR2Hk6anis/zoUosnWX6qlq",
    "RO4G+/t2qsWTv/LeImggHlGMpwX45j7rktmoLqpHAcnq/4nQnmGQFMdE5/Ytyg9c//DiMU3XeJj1",
    "uJGcCH/UELKK03o4uWNVf4+M+3P3ipP1S5ECfbX+JsunYrV/6qhWbFOxd54bBfKTP/ctSrgI4bgh",
    "eZd+SIp1QVGdghnY9A3PDl9/DeNaqy6xDdSqkq6FHPnDb3ecRSOv9kqh0iXW2f2mWS55avUnTcDB",
    "cGaos+3LHBG8LxO9HDnXz8WQvBWf613CyI8mWgnaXqtbvTO/oXp+BbiENRAO4Up8UY5erRTgfeFs",
    "9I+cK9cpICZCeGSSNe9h1wu8M1MY3F6ZZKARaBv3fzygK4ze3VMpR0asGGXXtQlsNVLzNWhPrBGf",
    "wwrW5inQD6kzRJ8ILbD7IPlnH8GF0TsXQFndKECBhTkgf74DGF+m6xEuagCkYslUutnMQBGUPhZn",
    "xJI8EfWqM57EkLjh6YnxbEMUPhw78XC/XQpA0hx3gCBYnJDfi85vuCMc9hRGg/8bI+1VC2ott+rO",
    "qSbrt6G7Kc1kqI9LRrcOlVG8K8oKEDsHcxaR93hhAOpzkNvw2X/fpTwxNpavGPo1ScQWKk/DWe4Y",
    "3Uej5EBN2sXyyEKmLEqJtzfnSWCsLMrrqrJQyhLQVkWzsg9RUhOpFNsAjCN/IaNkONuH3bIZFwbf",
    "QZsYNPoukj7E8I0uvlg5UHN+OEBBxYXflQ/NUwCuMzOMITPYHRKl0htZjv+HDeXqGDJfia2whsDE",
    "M2X0Dsmen/886rYB3Ebpt7BIN4uI1FrsBoMq43rCGleF0BtEVtH0XtNO1BUFzTDJL0OqlojJN737",
    "vtHgUd0pe5smv0WBdqweMYFe/27hoTobbZFooEr+/7BiRuUkRxbr1UIbynHl2916ZtlkXEudktwa",
    "tF0LI8wmgi8uaA==\"}"
  ];
  stdout.writeln(chunks.join());
}
