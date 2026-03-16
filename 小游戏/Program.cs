namespace 小游戏
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1.控制台基础设置
            //隐藏光标
            Console.CursorVisible = false;
            //设置控制台大小
            int w = 50;
            int h = 30;
            Console.SetWindowSize(w, h);
            Console.SetBufferSize(w, h);




            #endregion


            #region 2.多个场景
            int nowSceneID = 1;
            //游戏结束时显示的内容
            string gameoverInfo = "";

            while (true)
            {
                bool isQuitWhile = false;
                switch (nowSceneID)
                {
                    case 1:

                        Console.Clear();
                        #region 3.开始场景逻辑
                        Console.SetCursorPosition(w / 2 - 7, 8);
                        Console.Write("唐老师营救公主");

                        int fc = 0;
                        //输入
                        while (true)
                        {

                            Console.SetCursorPosition(w / 2 - 4, 12);
                            Console.ForegroundColor = fc == 0 ? ConsoleColor.Red : ConsoleColor.White;

                            Console.Write("开始游戏");
                            Console.SetCursorPosition(w / 2 - 4, 14);
                            Console.ForegroundColor = fc == 1 ? ConsoleColor.Red : ConsoleColor.White;
                            Console.Write("退出游戏");
                            char input = Console.ReadKey(true).KeyChar;
                            switch (input)
                            {
                                case 'W':
                                case 'w':
                                    fc--;
                                    if (fc < 0)
                                    {
                                        fc = 0;
                                    }
                                    break;
                                case 's':
                                case 'S':
                                    fc++;
                                    if (fc > 1)
                                    {
                                        fc = 1;
                                    }
                                    break;
                                case 'J':
                                case 'j':
                                    if (fc == 0)
                                    {

                                        nowSceneID = 2;
                                        isQuitWhile = true;
                                    }
                                    else
                                    {
                                        Environment.Exit(0);
                                    }


                                    break;
                            }
                            if (isQuitWhile)
                            {
                                break;
                            }
                        }
                        #endregion
                        break;
                    case 2:
                        Console.Clear();
                        //游戏场景的死循环  专门用来检测 玩家 输入 循环相关
                        #region 4.不变的红墙相关内容
                        Console.ForegroundColor = ConsoleColor.Red;
                        //横着的
                        for (int i = 0; i < w; i += 2)
                        {
                            Console.SetCursorPosition(i, 0);
                            Console.Write("■");
                            Console.SetCursorPosition(i, h - 1);
                            Console.Write("■");
                            Console.SetCursorPosition(i, h - 6);
                            Console.Write("■");


                        }
                        //竖着的

                        for (int i = 0; i < h; i++)
                        {
                            Console.SetCursorPosition(0, i);
                            Console.Write("■");

                            Console.SetCursorPosition(w - 2, i);
                            Console.Write("■");

                        }
                        #endregion
                        #region 5.Boss属性相关

                        int bossX = 24;
                        int bossY = 15;
                        int bossAtkMin = 6;
                        int bossAtkMax = 13;
                        int bossHp = 100;
                        //Console.ForegroundColor = ConsoleColor.Green;
                        //声明一个颜色变量
                        ConsoleColor bossColor = ConsoleColor.Green;
                        string bossIcon = "■";
                        #endregion
                        #region 6.player属性相关
                        int playerX = 4;
                        int playerY = 4;
                        int playerAtkMin = 8;
                        int playerAtkMax = 12;
                        int playerHp = 100;
                        ConsoleColor playerColor = ConsoleColor.Yellow;
                        string playerIcon = "●";

                        #endregion
                        #region 8.公主属性
                        int princessX = 24;
                        int princessY = 5;
                        string princessIcon = "★";
                        ConsoleColor princesscolor = ConsoleColor.Blue;

                        #endregion
                        bool isfight = false;
                        //用于跳出循环
                        bool isover = false;
                        char playerinput;
                        //Console.WriteLine("游戏场景");
                        while (true)
                        {
                            #region 5.boss相关
                            if (bossHp > 0)
                            {
                                Console.SetCursorPosition(bossX, bossY);
                                Console.ForegroundColor = bossColor;
                                Console.Write(bossIcon);
                            }
                            #endregion
                            #region 8.公主相关
                            else
                            {
                                Console.SetCursorPosition(princessX, princessY);
                                Console.ForegroundColor = princesscolor;
                                Console.Write(princessIcon);
                            }
                            #endregion

                            #region 6.玩家移动相关

                            Console.SetCursorPosition(playerX, playerY);
                            Console.ForegroundColor = playerColor;
                            Console.Write(playerIcon);

                            playerinput = Console.ReadKey(true).KeyChar;
                            //战斗状态处理什么逻辑
                            if (isfight)
                            {
                                //只会处理J键
                                if (playerinput == 'j' || playerinput == 'J')
                                {

                                    if (playerHp <= 0)
                                    {
                                        //输掉了 应该直接显示游戏结束画面
                                        nowSceneID = 3;
                                        gameoverInfo = "游戏失败";
                                        break;
                                    }
                                    else if (bossHp <= 0)
                                    {
                                        //BOSS 擦除
                                        Console.SetCursorPosition(bossX, bossY);
                                        Console.Write("  ");
                                        isfight = false;
                                    }
                                    else
                                    {

                                        //玩家打怪物

                                        Random r = new Random();
                                        //得到随机攻击力
                                        int atk = r.Next(playerAtkMin, playerAtkMax);
                                        //得到怪物血量
                                        bossHp -= atk;
                                        //打印信息
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        //擦除这一行上次显示的内容
                                        Console.SetCursorPosition(2, h - 4);
                                        Console.Write("                                        ");
                                        Console.SetCursorPosition(2, h - 4);
                                        Console.Write("你对Boss造成了{0}点伤害，Boss剩余血量{1}", atk, bossHp);
                                        Console.SetCursorPosition(2, h - 3);


                                        //怪物打玩家
                                        if (bossHp > 0)
                                        {
                                            atk = r.Next(bossAtkMin, bossAtkMax);
                                            playerHp -= atk;


                                            Console.ForegroundColor = ConsoleColor.Yellow;
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("                                        ");
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("Boss对你造成了{0}点伤害，玩家剩余血量{1}", atk, playerHp);
                                            //如果把玩家打死了 做什么
                                            if (playerHp <= 0)
                                            {
                                                Console.SetCursorPosition(2, h - 2);
                                                Console.Write("YOU ARE DEAD");
                                            }


                                        }
                                        else
                                        {
                                            //删除战斗的信息
                                            Console.SetCursorPosition(2, h - 5);
                                            Console.Write("                                        ");
                                            Console.SetCursorPosition(2, h - 4);
                                            Console.Write("                                        ");
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("                                        ");
                                            Console.SetCursorPosition(2, h - 5);
                                            //显示恭喜胜利的信息
                                            Console.Write("恭喜胜利，快去营救公主");

                                            Console.SetCursorPosition(2, h - 4);
                                        }
                                    }

                                }
                            }
                            //非战斗状态处理什么逻辑
                            else
                            {
                                Console.SetCursorPosition(playerX, playerY);
                                Console.Write("  ");
                                switch (playerinput)
                                {
                                    case 'W':
                                    case 'w':
                                        playerY--;
                                        if (playerY < 1)
                                        {

                                            playerY = 1;
                                        }
                                        else if (playerX == bossX && playerY == bossY && bossHp > 0)
                                        {
                                            playerY++;
                                        }
                                        else if (playerX == princessX && playerY == princessY && bossHp <= 0)
                                        {

                                            playerY++;
                                        }
                                        break;
                                    case 'A':
                                    case 'a':
                                        playerX -= 2;
                                        if (playerX < 2)
                                        {
                                            playerX = 2;
                                        }
                                        else if (playerX == bossX && playerY == bossY && bossHp > 0)
                                        {
                                            playerX += 2;
                                        }
                                        else if (playerX == princessX && playerY == princessY && bossHp <= 0)
                                        {

                                            playerX += 2;
                                        }
                                        break;
                                    case 'S':
                                    case 's':
                                        playerY++;
                                        if (playerY > h - 7)
                                        {
                                            playerY = h - 7;
                                        }
                                        else if (playerX == bossX && playerY == bossY && bossHp > 0)
                                        {
                                            playerY--;
                                        }
                                        else if (playerX == princessX && playerY == princessY && bossHp <= 0)
                                        {

                                            playerY--;
                                        }
                                        break;
                                    case 'D':
                                    case 'd':
                                        playerX += 2;
                                        if (playerX > w - 4)
                                        {
                                            playerX = w - 4;
                                        }
                                        else if (playerX == bossX && playerY == bossY && bossHp > 0)
                                        {
                                            playerX -= 2;
                                        }
                                        else if (playerX == princessX && playerY == princessY && bossHp <= 0)
                                        {

                                            playerX -= 2;
                                        }
                                        break;
                                    case 'j':
                                    case 'J':
                                        if ((playerX == bossX && playerY == bossY + 1 ||
                                            playerX == bossX && playerY == bossY - 1 ||
                                            playerX == bossX + 2 && playerY == bossY ||
                                             playerX == bossX - 2 && playerY == bossY) && bossHp > 0)
                                        {
                                            isfight = true;
                                            Console.SetCursorPosition(2, h - 5);
                                            Console.Write("开始和战斗了，按J键继续");
                                            Console.SetCursorPosition(2, h - 4);
                                            Console.Write("玩家当前血量为{0}", playerHp);
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("boss当前血量为{0}", bossHp);

                                        }
                                        //判断是否在公主身边
                                        else if ((playerX == princessX && playerY == princessY + 1 ||
                                            playerX == princessX && playerY == princessY - 1 ||
                                            playerX == princessX + 2 && playerY == princessY ||
                                             playerX == princessX - 2 && playerY == princessY) && bossHp <= 0)
                                        {
                                            nowSceneID = 3;
                                            gameoverInfo = "游戏通关";
                                            isover = true;
                                            break;

                                        }



                                        break;


                                }
                            }





                            #endregion


                            if (isover == true)
                            {
                                break;
                            }
                        }


                        break;
                    case 3:
                        Console.Clear();
                        Console.SetCursorPosition(w / 2 - 4, 5);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("GameOver");

                        Console.SetCursorPosition(w / 2 - 4, 7);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(gameoverInfo);
                        int noSel = 0;
                        while (true) {
                            bool isquitEnd=false;
                            Console.SetCursorPosition(w / 2 - 6, 9);
                            Console.ForegroundColor = noSel==0?ConsoleColor.Red:ConsoleColor.White;
                            Console.Write("回到开始界面");
                            Console.SetCursorPosition(w / 2 - 4, 11);
                            Console.ForegroundColor = noSel == 1 ? ConsoleColor.Red : ConsoleColor.White;
                            Console.Write("退出游戏");
                            char input = Console.ReadKey(true).KeyChar;
                            switch (input)
                            {
                                case 'W':
                                case 'w':
                                    --noSel;
                                    if (noSel < 0) {
                                        noSel = 0; 
                                    }
                                    break;
                                case 'A':
                                case 'a':
                                    break;
                                case 'S':
                                case 's':
                                    ++noSel;
                                    if (noSel >1)
                                    {
                                        noSel = 1;
                                    }
                                    break;
                                case 'D':
                                case 'd':
                                    break;
                                case 'J':
                                case 'j':
                                    if (noSel ==0) 
                                    { 
                                        nowSceneID = 1;
                                        isquitEnd=true;
                                    }
                                    else
                                    {
                                        Environment.Exit(0);
                                    }
                                    break;
                            }
                            if (isquitEnd)
                            {
                                break;
                            }
                        }
                        break;


                }



            }



            #endregion



        }
    }
}
