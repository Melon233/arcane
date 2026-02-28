需要一个逻辑和渲染分离的ui系统
使用mvvm，model-view-viewmodel 设计模式
引起系统状态发生变化的原因只有两个，玩家操作和逻辑自计算变化
玩家的物理操作由view接受并发送操作事件给viewmodel并触发对应绑定的逻辑
自逻辑变化直接修改model并通知viewmodel修改了什么数据改成了什么
model数据并不是ui独占的数据，ui只是对游戏世界数据的一种外显
所以model的数据是数据中心数据的一个view

设想有这样一个ui系统
主菜单
    注册/登陆
局内ui
    角色
    背包
    编队
    任务





ecs-entity-component-system
玩家
    生命值
    攻击力
    防御力
    速度
    暴击
    暴伤


