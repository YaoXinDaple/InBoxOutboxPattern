## 收件箱和发现箱模式示例

1.在src文件夹中分别创建两个子文件夹，文件夹名分别为Customer和Attendee。
2.分别在两个子文件夹中创建四个项目。分别为Domain, Application, Infrastructure, API。
    2.1 在Customer文件中实现一个CreateCustomerCommand流程，并在保存Custoer到数据库时，将CustomerCreatedDomainEvent保存到DomainEvent数据库表中。通过Quartz将DomainEvent表中的数据发布到消息总线。
    2.2 在Attendee文件的Application项目中从事件总线中接收消息，首先持久化到本地的InboxMessage表中。另外也通过Quartz扫描InboxMessage表中的数据，并处理这些消息。
    2.3 Attendee消费InboxMessage时，要注意检查幂等性。
3.Customer和Attendee在Infrastructure中定义各自的DbContext，使用不同的schema。
4.使用EFCore作为ORM框架，使用SQL Server作为数据库。
5.使用MediatR作为应用层的CQRS框架。
6.使用Masstransit作为消息总线。



