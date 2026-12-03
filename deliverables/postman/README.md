# Coleção Postman do EcoCycle

Importe `EcoCycle.postman_collection.json` e `EcoCycle.postman_environment.json` no Postman. Selecione o ambiente e ajuste `baseUrl`, usuários e senhas conforme sua configuração. A interface Blazor fica em `http://localhost:8081`. Em **Autenticação**, execute **Emitir token**, **Token de logística** e/ou **Token de administrador** conforme o endpoint; cada requisição salva o token do respectivo papel automaticamente.

A requisição de descarte de 400 kg no Bloco A alcança o limiar de 80%, cria uma ordem e atualiza o volume. Use **Registrar e-waste perigoso** para popular a auditoria. Liste as ordens para atualizar automaticamente `orderId` e, em seguida, conclua a ordem para testar o reset de volume. Para reiniciar os dados de demonstração, pare o Compose e remova o volume local conscientemente.
