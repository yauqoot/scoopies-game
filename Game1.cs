// Author: Yauqoot Masaud
// File Name: main.cs 
// Project Name: PASS3
// Creation Date: May 29, 2023
// Modified Date: June 15, 2023
// Description: never ending icecreamshop themed game where player creates randomly generated orders and recieves money based on accuracy and speed

using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using Animation2D;
using Helper;


namespace PASS3
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {
        //random number generator
        static Random rng = new Random();

        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        //mouse and keyboard states with previous states
        MouseState mouse;
        MouseState prevMouse;
        KeyboardState kb;
        KeyboardState prevKb;

        //declare mouse position
        Vector2 mousePos;

        //create int for game states and label states
        int gameState = 0;
        const int MENU = 0;
        const int PRE_GAME = 1;
        const int ORDER_STATE = 2;
        const int GAME = 3;
        const int END_GAME = 4;

        //create int for in-game states and label states 
        int inGameState = 0;
        const int CONE_STATE = 0;
        const int FLAVOUR_STATE = 1;
        const int SCOOP_STATE = 2;
        const int SYRUP_STATE = 3;
        const int TOPPINGS_STATE = 4;

        //create int for end-game states and label states
        int inEndGameState = 0;
        const int DNF = 0;
        const int FINISHED = 1;

        //constants for play and exit button
        const int PLAY = 0;
        const int EXIT = 1;

        //constants for the order components
        const int CONTAINER = 0;
        const int FLAVOUR_ONE = 1;
        const int FLAVOUR_TWO = 2;
        const int SYRUP = 3;
        const int TOPPING = 4;

        //constants for container type for order
        const int CUP = 0;
        const int CONE = 1;

        //constants for flavour, syrup and toppings types for order
        const int SPRINKLES = 0;
        const int CARAMEL = 0;
        const int VANILLA = 0;
        const int CHOCOLATE = 1;
        const int STRAWBERRY = 2;
        const int COOKIES = 2;

        //bools to see if buttons are hovered over
        bool[] hoverMenuBtn = { false, false };
        bool[] hoverContBtn = { false, false };
        bool[] hoverFlavourBtn = { false, false, false };

        //ints for the screen dimensions
        int screenWidth;
        int screenHeight;

        //Texture2D arrays for different characters
        Texture2D[] characters = new Texture2D[10];

        //Declare all background images
        Texture2D conveyorBelt;
        Texture2D pockaDot;
        Texture2D blueStripe;
        Texture2D sprinkleBg;
        Texture2D menuBg;
        Texture2D stripeBg;

        //Texture2D for all game sprites
        Texture2D circleImg;
        Texture2D blackImg;
        Texture2D chocochipBowlImg;
        Texture2D chocoToppingImg;
        Texture2D chocolateImg;
        Texture2D caramelImg;
        Texture2D strawberryImg;
        Texture2D cookieImg;
        Texture2D bannerImg;
        Texture2D icecreamImg;
        Texture2D scoopImg;
        Texture2D scooperImg;
        Texture2D sprinkleBowlImg;
        Texture2D sprinkleImg;
        Texture2D bottleImg;
        Texture2D cookietoppingImg;
        Texture2D syrupImg;
        Texture2D orderImg;
        Texture2D titleBackImg;
        Texture2D neonBoxImg;
        Texture2D tenDollarImg;
        Texture2D fiveDollarImg;
        Texture2D dollarImg;
        Texture2D sadImg;

        //Arraay to hold cone and cup for the container type
        Texture2D[] containerImg = new Texture2D[2];
        Rectangle[] containerRec = new Rectangle[2];

        //Texture2D and rectangle array for menu buttons
        Texture2D[] menuButtons = new Texture2D[2];
        Rectangle[] menuButtonsRec = new Rectangle[2];

        //declare rectangles for all the backgrounds
        Rectangle conveyorBeltRec;
        Rectangle stripeBgRec;
        Rectangle pockaDotRec;
        Rectangle sprinkleBgRec;
        Rectangle blueStripeRec;
        Rectangle menuBgRec;

        //declare rectangles for all game sprites
        Rectangle blackRec1;
        Rectangle blackRec2;
        Rectangle blackRec3;
        Rectangle circleRec;
        Rectangle characterRec;
        Rectangle chocochipBowlRec;
        Rectangle chocoToppingRec;
        Rectangle tenDollarRec;
        Rectangle fiveDollarRec;
        Rectangle dollarRec1;
        Rectangle dollarRec2;
        Rectangle dollarRec3;
        Rectangle dollarRec4;
        Rectangle cookietoppingRec;
        Rectangle chocolateRec;
        Rectangle caramelRec;
        Rectangle strawberryRec;
        Rectangle bannerRec;
        Rectangle cookieRec;
        Rectangle icecreamRec1;
        Rectangle icecreamRec2;
        Rectangle icecreamRec3;
        Rectangle scoopRec;
        Rectangle scoopRec2;
        Rectangle scooperRec;
        Rectangle sprinkleBowlRec;
        Rectangle sprinkleRec;
        Rectangle bottleRec;
        Rectangle syrupRec;
        Rectangle bottleRec2;
        Rectangle bottleRec3;
        Rectangle orderRec;
        Rectangle titleBackRec;
        Rectangle neonBoxRec1;
        Rectangle neonBoxRec2;
        Rectangle neonBoxRec3;
        Rectangle sadRec;

        //Declare all fonts
        SpriteFont titleFont;
        SpriteFont sunnyFont;
        SpriteFont orderFont;

        //Declare all text positions
        Vector2 titlePos;
        Vector2 orderPos;
        Vector2 dayNumPos;
        Vector2 msgPos;
        Vector2 msg2Pos;
        Vector2 totalMoneyPos;
        Vector2 playerMoneyPos;
        Vector2 dayMoneyPos;

        //int and string holding the day number
        int dayNum = 1;
        string dayNumDis = "";

        //ints to hold total order number
        int orderNum = 1;

        //total orders for that day and the current day orders
        int dayTotalOrders = 2;
        int dayCurrentOrders = 0;

        //arrays to hold randomly generated order and what the player chooses
        int[] order = { 0, 0, 0, 0, 0 };
        int[] playerOrder = { 0, 0, 0, 0, 0 };

        //string to hold the name of each component in the array 
        string[] orderNames = new string[5];

        //int to see which icecream scoop the player is on
        int flavourNum = 1;

        //ints to hold the payments, tips, and total
        int payment = 0;
        int tips = 0;
        int customerMoney = 0;

        //int to hold the day's money and total money
        int dayMoney = 0;
        int totalMoney = 0;

        //int to hold the money that the player selected
        int playerMoney = 0;

        //int to randomly generate the customer image
        int characterNum;

        //declare all timers
        Timer orderPreTimer;
        Timer dayTimer;
        Timer orderTimer;

        //strings for messages
        string msg = "";
        string msg2 = "";
        string totalMoneyDis = "";
        string playerMoneyDis = "";
        string dayMoneyDis = "";

        //state all audios
        Song menuMusic;
        Song orderMusic;
        Song gameMusic;
        Song endMusic;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            //set screen dimensions
            graphics.PreferredBackBufferWidth = 1000;
            graphics.PreferredBackBufferHeight = 600;

            //apply changes
            graphics.ApplyChanges();

            //make mouse visible
            IsMouseVisible = true;

            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            //set screen width and height
            screenWidth = graphics.GraphicsDevice.Viewport.Width;
            screenHeight = graphics.GraphicsDevice.Viewport.Height;

            //load all background images
            conveyorBelt = Content.Load<Texture2D>("Images/Backgrounds/conveyor");
            pockaDot = Content.Load<Texture2D>("Images/Backgrounds/pockaDOT");
            sprinkleBg = Content.Load<Texture2D>("Images/Backgrounds/sprinklebg");
            menuBg = Content.Load<Texture2D>("Images/Backgrounds/menu background");
            stripeBg = Content.Load<Texture2D>("Images/Backgrounds/stripebackground");
            blueStripe = Content.Load<Texture2D>("Images/Backgrounds/bluestripe");

            //load all images in the characters array
            characters[0] = Content.Load<Texture2D>("Images/Sprites/character one");
            characters[1] = Content.Load<Texture2D>("Images/Sprites/character two");
            characters[2] = Content.Load<Texture2D>("Images/Sprites/character three");
            characters[3] = Content.Load<Texture2D>("Images/Sprites/character four");
            characters[4] = Content.Load<Texture2D>("Images/Sprites/character five");
            characters[5] = Content.Load<Texture2D>("Images/Sprites/character six");
            characters[6] = Content.Load<Texture2D>("Images/Sprites/character seven");
            characters[7] = Content.Load<Texture2D>("Images/Sprites/character eight");
            characters[8] = Content.Load<Texture2D>("Images/Sprites/character nine");
            characters[9] = Content.Load<Texture2D>("Images/Sprites/character ten");

            //load all in game sprites
            circleImg = Content.Load<Texture2D>("Images/Sprites/white circle");
            bannerImg = Content.Load<Texture2D>("Images/Sprites/pinkbanner");
            blackImg = Content.Load<Texture2D>("Images/Sprites/black");
            chocochipBowlImg = Content.Load<Texture2D>("Images/Sprites/chocochip bowl");
            containerImg[CUP] = Content.Load<Texture2D>("Images/Sprites/cup");
            containerImg[CONE] = Content.Load<Texture2D>("Images/Sprites/cone");
            cookietoppingImg = Content.Load<Texture2D>("Images/Sprites/cookie topping");
            icecreamImg = Content.Load<Texture2D>("Images/Sprites/icecream texture");
            scooperImg = Content.Load<Texture2D>("Images/Sprites/scooper");
            scoopImg = Content.Load<Texture2D>("Images/Sprites/scoop");
            sprinkleBowlImg = Content.Load<Texture2D>("Images/Sprites/sprinkles bowl");
            bottleImg = Content.Load<Texture2D>("Images/Sprites/bottle");
            syrupImg = Content.Load<Texture2D>("Images/Sprites/syrup");
            cookieImg = Content.Load<Texture2D>("Images/Sprites/cookie plate");
            chocolateImg = Content.Load<Texture2D>("Images/Sprites/chocolate");
            strawberryImg = Content.Load<Texture2D>("Images/Sprites/strawberry");
            caramelImg = Content.Load<Texture2D>("Images/Sprites/caramel");
            sprinkleImg = Content.Load<Texture2D>("Images/Sprites/sprinkles");
            orderImg = Content.Load<Texture2D>("Images/Sprites/OrderPage");
            chocoToppingImg = Content.Load<Texture2D>("Images/Sprites/chocolate topping");
            tenDollarImg = Content.Load<Texture2D>("Images/Sprites/ten dollar");
            fiveDollarImg = Content.Load<Texture2D>("Images/Sprites/five dollar");
            dollarImg = Content.Load<Texture2D>("Images/Sprites/dollar coin");
            sadImg = Content.Load<Texture2D>("Images/Sprites/sad face");
            titleBackImg = Content.Load<Texture2D>("Images/Sprites/titleback");
            neonBoxImg = Content.Load<Texture2D>("Images/Sprites/neonbox");
            menuButtons[PLAY] = Content.Load<Texture2D>("Images/Sprites/StartButton");
            menuButtons[EXIT] = Content.Load<Texture2D>("Images/Sprites/ExitButton");

            //set all background rectangles
            conveyorBeltRec = new Rectangle(0, 0, screenWidth, screenHeight);
            pockaDotRec = new Rectangle(0, 0, screenWidth, screenHeight);
            sprinkleBgRec = new Rectangle(0, 0, screenWidth, screenHeight);
            menuBgRec = new Rectangle(0, 0, screenWidth, screenHeight);
            stripeBgRec = new Rectangle(0, 0, screenWidth, screenHeight);
            blueStripeRec = new Rectangle(0, 0, screenWidth, screenHeight);

            //set all sprite rectangles
            circleRec = new Rectangle(10, 10, circleImg.Width - 40, circleImg.Height - 40);
            characterRec = new Rectangle(circleRec.Center.X - characters[0].Width / 2, circleRec.Center.Y - characters[0].Height / 2, characters[0].Width, characters[0].Height);
            caramelRec = new Rectangle(0, 0, caramelImg.Width, caramelImg.Height);
            strawberryRec = new Rectangle(0, 0, strawberryImg.Width, strawberryImg.Height);
            chocolateRec = new Rectangle(0, 0, chocolateImg.Width, chocolateImg.Height);
            cookietoppingRec = new Rectangle(0, 0, cookietoppingImg.Width, cookietoppingImg.Height);
            chocochipBowlRec = new Rectangle(0, 0, chocochipBowlImg.Width, chocochipBowlImg.Height);
            chocoToppingRec = new Rectangle(0, 0, chocoToppingImg.Width, chocoToppingImg.Height);
            scooperRec = new Rectangle(0, 220, scooperImg.Width, scooperImg.Height);
            scoopRec = new Rectangle(0, 0, scoopImg.Width, scoopImg.Height);
            scoopRec2 = new Rectangle(0, 0, scoopImg.Width, scoopImg.Height);
            sprinkleBowlRec = new Rectangle(0, 0, sprinkleBowlImg.Width, sprinkleBowlImg.Height);
            bottleRec = new Rectangle(300, 150, bottleImg.Width / 2, bottleImg.Height / 2);
            bottleRec2 = new Rectangle(500, 150, bottleImg.Width / 2, bottleImg.Height / 2);
            bottleRec3 = new Rectangle(700, 150, bottleImg.Width / 2, bottleImg.Height / 2);
            caramelRec = new Rectangle(bottleRec.Center.X - caramelImg.Width / 4, bottleRec.Center.Y, caramelImg.Width / 2, caramelImg.Height / 2);
            chocolateRec = new Rectangle(bottleRec2.Center.X - caramelImg.Width / 4, bottleRec2.Center.Y, caramelImg.Width / 2, caramelImg.Height / 2);
            strawberryRec = new Rectangle(bottleRec3.Center.X - caramelImg.Width / 4, bottleRec3.Center.Y, caramelImg.Width / 2, caramelImg.Height / 2);
            syrupRec = new Rectangle(0, 0, syrupImg.Width, syrupImg.Height);
            cookieRec = new Rectangle(0, 0, cookieImg.Width, cookieImg.Height);
            bannerRec = new Rectangle(0, 40, bannerImg.Width, bannerImg.Height);
            sprinkleRec = new Rectangle(0, 0, sprinkleImg.Width, sprinkleImg.Height);
            orderRec = new Rectangle(screenWidth / 4 + 30, 20, 400, screenHeight - 40);
            blackRec1 = new Rectangle(0, 0, blackImg.Height, blackImg.Width);
            blackRec2 = new Rectangle(0, 0, blackImg.Height, blackImg.Width);
            blackRec3 = new Rectangle(0, 0, blackImg.Height, blackImg.Width);
            icecreamRec1 = new Rectangle(0, 0, blackRec1.Width, blackRec1.Height);
            icecreamRec2 = new Rectangle(0, 0, blackRec1.Width, blackRec1.Height);
            icecreamRec3 = new Rectangle(0, 0, blackRec1.Width, blackRec1.Height);
            tenDollarRec = new Rectangle(0, 0, Convert.ToInt32(tenDollarImg.Width * 2.5), Convert.ToInt32(tenDollarImg.Height * 2.5));
            fiveDollarRec = new Rectangle(0, 0, tenDollarRec.Width, tenDollarRec.Height);
            dollarRec1 = new Rectangle(0, 0, Convert.ToInt32(dollarImg.Width / 1.5), Convert.ToInt32(dollarImg.Height / 1.5));
            dollarRec2 = new Rectangle(0, 0, dollarRec1.Width, dollarRec1.Height);
            dollarRec3 = new Rectangle(0, 0, dollarRec1.Width, dollarRec1.Height);
            dollarRec4 = new Rectangle(0, 0, dollarRec1.Width, dollarRec1.Height);
            sadRec = new Rectangle(0, 200, sadImg.Width, sadImg.Height);
            titleBackRec = new Rectangle(500, 20, titleBackImg.Width / 2 + 90, titleBackImg.Height / 3 + 10);
            neonBoxRec1 = new Rectangle(screenWidth / 2 - 300, 200, Convert.ToInt32(neonBoxImg.Width / 1.3), Convert.ToInt32(neonBoxImg.Height / 1.3));
            neonBoxRec2 = new Rectangle(screenWidth / 2 + 70, 200, Convert.ToInt32(neonBoxImg.Width / 1.3), Convert.ToInt32(neonBoxImg.Height / 1.3));
            neonBoxRec3 = new Rectangle(0, 0, Convert.ToInt32(neonBoxImg.Width / 1.3), Convert.ToInt32(neonBoxImg.Height / 1.3));
            containerRec[CUP] = new Rectangle((neonBoxRec2.X + neonBoxRec2.Width / 2) - (Convert.ToInt32(containerImg[CUP].Width / 1.5) / 2), (neonBoxRec2.Y + neonBoxRec2.Height / 2) - (Convert.ToInt32(containerImg[CUP].Height / 1.5) / 2),
                Convert.ToInt32(containerImg[CUP].Width / 1.5), Convert.ToInt32(containerImg[CUP].Height / 1.5));
            containerRec[CONE] = new Rectangle((neonBoxRec1.X + neonBoxRec1.Width / 2) - (Convert.ToInt32(containerImg[CONE].Width / 1.5) / 2), (neonBoxRec1.Y + neonBoxRec1.Height / 2) - (Convert.ToInt32(containerImg[CONE].Height / 1.5) / 2),
                Convert.ToInt32(containerImg[CONE].Width / 1.5), Convert.ToInt32(containerImg[CONE].Height / 1.5));
            menuButtonsRec[PLAY] = new Rectangle(600, 200, Convert.ToInt32(menuButtons[PLAY].Width / 2.5), Convert.ToInt32(menuButtons[PLAY].Height / 2.5));
            menuButtonsRec[EXIT] = new Rectangle(600, 350, Convert.ToInt32(menuButtons[PLAY].Width / 2.5), Convert.ToInt32(menuButtons[PLAY].Height / 2.5));

            //load all sprite fonts
            titleFont = Content.Load<SpriteFont>("Fonts/TitleFont");
            sunnyFont = Content.Load<SpriteFont>("Fonts/SunnyFont");
            orderFont = Content.Load<SpriteFont>("Fonts/OrderFont");

            //set all text positions
            titlePos = new Vector2(520, 30);
            orderPos = new Vector2(orderRec.X + 55, 100);
            dayNumPos = new Vector2(0, 0);
            msgPos = new Vector2(0, 60);
            msg2Pos = new Vector2(0, 130);
            totalMoneyPos = new Vector2(5, 5);
            playerMoneyPos = new Vector2(0, 0);
            dayMoneyPos = new Vector2(0, 7);

            //set all timers
            orderPreTimer = new Timer(5000, false);
            dayTimer = new Timer(2000, false);
            orderTimer = new Timer(60000, false);
            mousePos = new Vector2(mouse.X, mouse.Y);

            //load sounds
            menuMusic = Content.Load<Song>("Audio/Music/title music");
            orderMusic = Content.Load<Song>("Audio/Music/order music");
            gameMusic = Content.Load<Song>("Audio/Music/game music");
            endMusic = Content.Load<Song>("Audio/Music/end music");

            //set media player volume to 0.8
            MediaPlayer.Volume = 0.8f;

            //Set the MediaPlayer to loop the song
            MediaPlayer.IsRepeating = true;
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            //get the mouse state and previous mouse states
            prevMouse = mouse;
            mouse = Mouse.GetState();
            mousePos = new Vector2(mouse.X, mouse.Y);

            //get the key and prev key state
            prevKb = kb;
            kb = Keyboard.GetState();

            //update the gametime
            base.Update(gameTime);

            //update order timer
            orderTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);

            //switch statement for game state
            switch (gameState)
            { 
                case MENU:
                    //check if the media player is not playing anything
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        //play the menu music
                        MediaPlayer.Play(menuMusic);
                        
                    }

                    //Reset the title back rectangle
                    titleBackRec = new Rectangle(500, 20, titleBackImg.Width / 2 + 90, titleBackImg.Height / 3 + 10);

                    //set the total money display text
                    totalMoneyDis = "Money: $" + totalMoney;

                    //set the hover bools to false
                    hoverMenuBtn[PLAY] = false;
                    hoverMenuBtn[EXIT] = false;

                    //check if the mouse is on the play button
                    if (menuButtonsRec[PLAY].Contains(mouse.Position))
                    {
                        //set play hover bool to true
                        hoverMenuBtn[PLAY] = true;

                        //check if the user clicked
                        if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                        {
                            //set game state to pre-game
                            gameState = PRE_GAME;

                            //Call the set up pre-gam method
                            SetUpPreGame();
                        }
                    }

                    //check if the mouse is on the exit button
                    if (menuButtonsRec[EXIT].Contains(mouse.Position))
                    {
                        //set exit hover bool to true
                        hoverMenuBtn[EXIT] = true;

                        //check if user clicked
                        if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                        {
                            //exit console
                            Exit();
                        }
                    }
                    break;
                case PRE_GAME:
                    //check if the media player is not playing anything
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        //play the order music
                        MediaPlayer.Play(orderMusic);
                    }

                    //set current day orders to 0 
                    dayCurrentOrders = 0;

                    //randomly generate a number for the character array
                    characterNum = rng.Next(0, 10);

                    //set the display text to the day number
                    dayNumDis = "DAY " + dayNum;

                    //update and activate the day timer
                    dayTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
                    dayTimer.Activate();

                    //check if the day timer is complete
                    if (dayTimer.IsFinished())
                    {
                        //call the method to randomly generate an order
                        CreateOrder();

                        //set game state to the order state
                        gameState = ORDER_STATE;

                        //add one to the days current order
                        dayCurrentOrders++;
                    }
                    break;

                case ORDER_STATE:
                    //check if the media player is not playing anything
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        //play the order music
                        MediaPlayer.Play(orderMusic);
                    }

                    //set the day money display text and its x position
                    dayMoneyDis = "Day's Money: $" + dayMoney;
                    dayMoneyPos.X = screenWidth - titleFont.MeasureString(dayMoneyDis).X - 10;

                    //reposition the order page rectangle and text position
                    orderRec = new Rectangle(screenWidth / 4 + 30, 20, 400, screenHeight - 40);
                    orderPos = new Vector2(orderRec.X + 55, 100);

                    //update and activate the order pre timer
                    orderPreTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
                    orderPreTimer.Activate();

                    //check if the orderPreTimer finished
                    if (orderPreTimer.IsFinished())
                    {
                        //call the method to set up the cone state
                        SetUpCone();

                        //reset and activate the order TIMER
                        orderTimer = new Timer(60000, false);
                        orderTimer.Activate();

                        //set game state to game 
                        gameState = GAME;

                        //set in-game state to the cone state
                        inGameState = CONE_STATE;
                    }
                    break;

                case GAME:
                    //check if the media player is not playing anything
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        //play the menu music
                        MediaPlayer.Play(gameMusic);
                    }

                    //set the day money display text and its x position
                    dayMoneyDis = "Day's Money: $" + dayMoney;
                    dayMoneyPos.X = screenWidth - titleFont.MeasureString(dayMoneyDis).X - 10;

                    //check if the order timer is finished
                    if (orderTimer.IsFinished())
                    {
                        //deactivate the order timer
                        orderTimer.Deactivate();

                        //set the gamestate to end-game 
                        gameState = END_GAME;

                        //set up the end state
                        SetUpEnd();

                        //set the end-game state to did not finish
                        inEndGameState = DNF;
                    }

                    //check if the order timer is still active
                    if (orderTimer.IsActive())
                    {
                        //switch statement for the game state
                        switch (inGameState)
                        {
                            case CONE_STATE:
                                //reposition the character icon
                                circleRec.X = orderRec.Center.X - circleRec.Width / 2;
                                characterRec.X = orderRec.Center.X - characterRec.Width / 2;
                                characterRec = new Rectangle(circleRec.Center.X - characters[0].Width / 2, circleRec.Center.Y - characters[0].Height / 2, characters[0].Width, characters[0].Height);

                                //call the method to reposition the instruction message
                                PositionInstructions();

                                //set the hover bools to false
                                hoverContBtn[CONE] = false;
                                hoverContBtn[CUP] = false;

                                //check if the mouse is on the cup button
                                if (neonBoxRec2.Contains(mouse.Position))
                                {
                                    //set the cup hover bool to true
                                    hoverContBtn[CUP] = true;

                                    //check if the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the container component of the player order array to cup
                                        playerOrder[CONTAINER] = CUP;

                                        //set the in-game state to flavour state
                                        inGameState = FLAVOUR_STATE;

                                        //set up the flavour state
                                        SetUpFlavour();
                                    }
                                }

                                //check if the mouse is on the cone button
                                if (neonBoxRec1.Contains(mouse.Position))
                                {
                                    //set the cup hover bool to true
                                    hoverContBtn[CONE] = true;

                                    //check if the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the container component in the player order array to cone
                                        playerOrder[CONTAINER] = CONE;

                                        //set the in-game state to flavour state
                                        inGameState = FLAVOUR_STATE;

                                        //set up the flavour state
                                        SetUpFlavour();
                                    }
                                }
                                break;
                            case FLAVOUR_STATE:
                                //reposition the icecream rectangle and it's outline
                                blackRec1 = new Rectangle(orderRec.Width + 100, 200, blackImg.Height, blackImg.Width);
                                icecreamRec1 = new Rectangle(blackRec1.X + 10, blackRec1.Y + 10, blackRec1.Width - 20, blackRec1.Height - 20);

                                //set all hover bools to false
                                hoverFlavourBtn[VANILLA] = false;
                                hoverFlavourBtn[CHOCOLATE] = false;
                                hoverFlavourBtn[STRAWBERRY] = false;

                                //check if the users mouse is on the icecream
                                if (blackRec1.Contains(mouse.Position))
                                {
                                    //set the vanilla hover bool to true
                                    hoverFlavourBtn[VANILLA] = true;

                                    //check of the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the corresponding flavour number in the players order to vanilla
                                        playerOrder[flavourNum] = VANILLA;

                                        //set up the scooping state
                                        SetUpScoop();
                                    }
                                }

                                //check if the mouse is on the chocolate icecream
                                if (blackRec2.Contains(mouse.Position))
                                {
                                    //set the chocolate hover bool to true
                                    hoverFlavourBtn[CHOCOLATE] = true;

                                    //check if user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the corresponding flavour number in the player order to chocolate
                                        playerOrder[flavourNum] = CHOCOLATE;

                                        //set up the scooping state
                                        SetUpScoop();
                                    }
                                }

                                //check if the mouse is on the strawberry icecream
                                if (blackRec3.Contains(mouse.Position))
                                {
                                    //set the strawberry hover bool to true
                                    hoverFlavourBtn[STRAWBERRY] = true;

                                    //check if user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the corresponding flavour number in the player order to strawberry
                                        playerOrder[flavourNum] = STRAWBERRY;

                                        //set up the scooping state
                                        SetUpScoop();
                                    }
                                }
                                break;
                            case SCOOP_STATE:
                                //check if the mouse is on the scooper rectangle
                                if (scooperRec.Contains(mousePos))
                                {
                                    //check if the mouse is in the icecream rectangle
                                    if (mousePos.X >= icecreamRec1.X && mousePos.X <= (icecreamRec1.X + icecreamRec1.Width)
                                        && mouse.LeftButton == ButtonState.Pressed)
                                    {
                                        //set the scooper's x position to the mouse's position
                                        scooperRec.X = (int)mousePos.X - 30;
                                    }

                                    //check of the scooper was brought to the end of the rectangle
                                    if (scooperRec.X + scooperRec.Width >= icecreamRec1.X + icecreamRec1.Width)
                                    {
                                        //check if the flavour number has reached 2
                                        if (flavourNum == 2)
                                        {
                                            //set up the syrup state
                                            SetUpSyrup();

                                            //set in-game state to syrup state
                                            inGameState = SYRUP_STATE;
                                        }
                                        else
                                        {
                                            //add one to the flavour number
                                            flavourNum += 1;

                                            //reset the message for the new message
                                            msg = "Choose the second icecream flavour!";

                                            //reposition the instructions
                                            PositionInstructions();

                                            //set the ingame state to the flavour state
                                            inGameState = FLAVOUR_STATE;
                                        }
                                    }

                                    //check if the user let go of the mouse's left button
                                    if (mouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the scooper rectangle back to the start of the icecream
                                        scooperRec = new Rectangle(icecreamRec1.X, 220, scooperImg.Width, scooperImg.Height);
                                    }
                                }
                                else
                                {
                                    //set scooper rectangle back to the start of the ice cream
                                    scooperRec = new Rectangle(icecreamRec1.X, 220, scooperImg.Width, scooperImg.Height);
                                }
                                break;
                            case SYRUP_STATE:
                                //check if the mouse is on the caramel syrup
                                if (bottleRec.Contains(mouse.Position))
                                {
                                    //check if the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the syrup section of the player's order to caramel
                                        playerOrder[SYRUP] = CARAMEL;

                                        //set the in-game state to toppings state
                                        inGameState = TOPPINGS_STATE;

                                        //set up the toppings state
                                        SetUpToppings();
                                    }
                                }

                                //check if the mouse is on the chocolate syrup
                                if (bottleRec2.Contains(mouse.Position))
                                {
                                    //check if the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the syrup component of the players order to chocolate
                                        playerOrder[SYRUP] = CHOCOLATE;

                                        //set the in game state to the toppings state
                                        inGameState = TOPPINGS_STATE;

                                        //set up the toppings state
                                        SetUpToppings();
                                    }
                                }

                                //check if the mouse is on the strawberry syrup
                                if (bottleRec3.Contains(mouse.Position))
                                {
                                    //check if the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the syrup component of the players order to strawberry
                                        playerOrder[SYRUP] = STRAWBERRY;

                                        //set the in-game state to the toppings state
                                        inGameState = TOPPINGS_STATE;

                                        //set up the toppings state
                                        SetUpToppings();
                                    }
                                }
                                break;
                            case TOPPINGS_STATE:
                                //check if the mouse is on the sprinkles button
                                if (neonBoxRec1.Contains(mouse.Position))
                                {
                                    //check if the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the toppings component on the players order to sprinkles
                                        playerOrder[TOPPING] = SPRINKLES;

                                        //set the game state to end-game
                                        gameState = END_GAME;

                                        //set the in-game state to finished
                                        inEndGameState = FINISHED;

                                        //set up the finished state
                                        SetUpFinished();

                                        //set up the end state
                                        SetUpEnd();

                                        //call the method to check the accuracy of the order
                                        CheckOrder();
                                    }
                                }
                                if (neonBoxRec2.Contains(mouse.Position))
                                {
                                    //check if the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the toppings component on the players order to chocolate
                                        playerOrder[TOPPING] = CHOCOLATE;

                                        //set the game state to end-game
                                        gameState = END_GAME;

                                        //set the in-game state to finished
                                        inEndGameState = FINISHED;

                                        //set up the finished state
                                        SetUpFinished();

                                        //set up the end state
                                        SetUpEnd();

                                        //call the method to check the accuracy of the order
                                        CheckOrder();
                                    }
                                }
                                if (neonBoxRec3.Contains(mouse.Position))
                                {
                                    //check if the user clicked
                                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                    {
                                        //set the toppings component on the players order to cookies
                                        playerOrder[TOPPING] = COOKIES;

                                        //set the game state to end-game
                                        gameState = END_GAME;

                                        //set the in-game state to finished
                                        inEndGameState = FINISHED;

                                        SetUpFinished();

                                        //call the method to check the accuracy of the order
                                        CheckOrder();

                                        //set up the end state
                                        SetUpEnd();
                                    }
                                }
                                break;
                        }
                    }
                    break;
                case END_GAME:
                    //check if the media player is playing
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        //play the menu music
                        MediaPlayer.Play(endMusic);
                    }

                    //deactivate the order timer
                    orderTimer.Deactivate();

                    //switch statement for the end-game states
                    switch (inEndGameState)
                    {
                        case DNF:
                            //set the method for a failed order
                            msg = "You took too long, The customer left! Press Enter.";

                            //set the sad dace img rectangle's x position
                            sadRec.X = ((screenWidth + orderRec.Width) / 2) - (sadImg.Width / 2); 

                            //reposition the message
                            PositionInstructions();

                            //check if the enter key is down
                            if (kb.IsKeyDown(Keys.Enter))
                            {
                                //check if all the orders of the day are done
                                if (dayCurrentOrders == dayTotalOrders)
                                {
                                    //set game state to menu
                                    gameState = MENU;

                                    //call the set up game method
                                    SetUpGame();
                                }
                                else
                                {
                                    //set gamestate to order state
                                    gameState = ORDER_STATE;

                                    //call the set up game method
                                    SetUpGame();
                                }
                            }
                            break;
                        case FINISHED:
                            //call the methods to check the tip amount and total
                            CheckTips();
                            CheckCustomerMoney();

                            //re-set the message strings
                            msg = "You finished the order and got $" + payment + ". the customer tipped $" + tips + ".";

                            //reposition the text
                            PositionInstructions();

                            // set the display text to the player money
                            playerMoneyDis = "Amount: " + playerMoney;

                            //check if the mouse is on the ten dollar rectangle
                            if (tenDollarRec.Contains(mouse.Position))
                            {
                                //check if the user clicked
                                if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                {
                                    //add 10 to the player money
                                    playerMoney += 10;
                                }
                            }

                            //check if the mouse is on the five dollar rectangle
                            if (fiveDollarRec.Contains(mouse.Position))
                            {
                                //check if the user clicked
                                if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                {
                                    //add 5 to the player money
                                    playerMoney += 5;
                                }
                            }

                            //check if the mouse is on the first coin rectangle
                            if (dollarRec1.Contains(mouse.Position))
                            {
                                //check if the user clicked
                                if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                {
                                    //add 1 to the player money
                                    playerMoney += 1;
                                }
                            }

                            //check if the mouse is on the second coin rectangle
                            if (dollarRec2.Contains(mouse.Position))
                            {
                                //check if the user clicked
                                if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                {
                                    //add 1 to the player money
                                    playerMoney += 1;
                                }
                            }

                            //check if the mouse is on the third coin rectangle
                            if (dollarRec3.Contains(mouse.Position))
                            {
                                //check if the user clicked
                                if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                {
                                    //add 1 to the player money
                                    playerMoney += 1;
                                }
                            }

                            //check if the mouse is on the fourth coin rectangle
                            if (dollarRec4.Contains(mouse.Position))
                            {
                                //check if the user clicked
                                if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                                {
                                    //add 1 to the player money
                                    playerMoney += 1;
                                }
                            }

                            //check if the day orders are complete
                            if (dayCurrentOrders == dayTotalOrders)
                            {
                                //check if the enter key is down and the player selected the right amount of money
                                if (kb.IsKeyDown(Keys.Enter) && playerMoney == customerMoney)
                                {
                                    //set the game state to the menu
                                    gameState = MENU;

                                    //add one to the day number
                                    dayNum++;

                                    //add two to the total orders per day
                                    dayTotalOrders += 2;

                                    //add the customer money to the days money
                                    dayMoney = 0;

                                    //call the method to set up the game to repeat
                                    SetUpGame();

                                    //call the method to set up pregame
                                    SetUpPreGame();

                                    //add the order's money to the total money
                                    totalMoney += customerMoney;
                                }
                                //check if the enter key is down and the player did not select the right amount of money
                                else if (kb.IsKeyDown(Keys.Enter) && playerMoney != customerMoney)
                                {
                                    //set the message two 
                                    msg2 = "That wasn't right... Try again!";

                                    //set the player money to 0
                                    playerMoney = 0;
                                }

                            }
                            else
                            {
                                //check if the enter key is down and the player selected the right amount of money
                                if (kb.IsKeyDown(Keys.Enter) && playerMoney == customerMoney)
                                {
                                    //set the game state to order state
                                    gameState = ORDER_STATE;

                                    //set up for the game to repeat
                                    SetUpGame();

                                    //add the orders money to the days money 
                                    dayMoney += customerMoney;

                                    //add the order's money to the total money
                                    totalMoney += customerMoney;
                                }
                                //check if the enter key is down and the player did not select the right amount of money
                                else if (kb.IsKeyDown(Keys.Enter) && playerMoney != customerMoney)
                                {
                                    //set the message two 
                                    msg2 = "That wasn't right... Try again!";

                                    //set the player money to 0
                                    playerMoney = 0;
                                }
                            }
                            break;
                    }
                    break;
            }
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            base.Draw(gameTime);

            //begin the drawing
            spriteBatch.Begin();

            //switch statement for the game state
            switch (gameState)
            {
                case MENU:
                    //draw the background
                    spriteBatch.Draw(menuBg, menuBgRec, Color.White);

                    //draw the game title and back image
                    spriteBatch.Draw(titleBackImg, titleBackRec, Color.Purple);
                    spriteBatch.DrawString(sunnyFont, "SCOOPIES", titlePos, Color.HotPink);

                    //draw the buttons
                    spriteBatch.Draw(menuButtons[PLAY], menuButtonsRec[PLAY], ButtonColor(hoverMenuBtn[PLAY]));
                    spriteBatch.Draw(menuButtons[EXIT], menuButtonsRec[EXIT], ButtonColor(hoverMenuBtn[EXIT]));

                    //draw the total money 
                    spriteBatch.DrawString(titleFont, totalMoneyDis, totalMoneyPos, Color.Black);
                    break;
                case PRE_GAME:
                    //draw the baground
                    spriteBatch.Draw(menuBg, menuBgRec, Color.White);

                    //draw the day number and it's backing
                    spriteBatch.Draw(titleBackImg, titleBackRec, Color.Purple);
                    spriteBatch.DrawString(sunnyFont, "DAY " + dayNum, dayNumPos, Color.HotPink);
                    break;
                case ORDER_STATE:
                    //draw the background
                    spriteBatch.Draw(stripeBg, stripeBgRec, Color.White);

                    //draw the day money text
                    spriteBatch.DrawString(titleFont, dayMoneyDis, dayMoneyPos, Color.Black);

                    //draw the order paper and text
                    spriteBatch.Draw(orderImg, orderRec, Color.HotPink);
                    spriteBatch.DrawString(titleFont, "Order # " + Convert.ToString(orderNum).PadLeft(4, '0')
                        + "\n\n - Container \n            >> " + orderNames[CONTAINER]
                        + "\n - Flavour one \n            >> " + orderNames[FLAVOUR_ONE]
                        + "\n - Flavour two \n            >> " + orderNames[FLAVOUR_TWO]
                        + "\n - Syrup type \n            >> " + orderNames[SYRUP]
                        + "\n - Toppings \n            >> " + orderNames[TOPPING], orderPos, Color.Black);
                    break;
                case GAME:
                    //draw the day money text
                    spriteBatch.DrawString(titleFont, dayMoneyDis, dayMoneyPos, Color.Black);

                    //game state for the in-game state
                    switch (inGameState)
                    {
                        case CONE_STATE:
                            //draw the background
                            spriteBatch.Draw(blueStripe, blueStripeRec, Color.White);

                            //draw the day money text
                            spriteBatch.DrawString(titleFont, dayMoneyDis, dayMoneyPos, Color.Black);

                            //call the method to draw the order
                            DrawOrder();

                            //draw the boxes for the conatainers
                            spriteBatch.Draw(neonBoxImg, neonBoxRec1, Color.White);
                            spriteBatch.Draw(neonBoxImg, neonBoxRec2, Color.White);

                            //draw the cup and the cone in its boxes
                            spriteBatch.Draw(containerImg[CONE], containerRec[CONE], ContainerColor(hoverContBtn[CONE]));
                            spriteBatch.Draw(containerImg[CUP], containerRec[CUP], ContainerColor(hoverContBtn[CUP]));
                            break;

                        case FLAVOUR_STATE:
                            //set background color
                            GraphicsDevice.Clear(Color.Tan);

                            //call method to draw the order
                            DrawOrder();

                            //draw the container that the player chose
                            spriteBatch.Draw(containerImg[playerOrder[CONTAINER]], containerRec[playerOrder[CONTAINER]], Color.White);

                            //draw the boxes for the icecream flavours to sit ontop of
                            spriteBatch.Draw(blackImg, blackRec1, Color.White);
                            spriteBatch.Draw(blackImg, blackRec2, Color.White);
                            spriteBatch.Draw(blackImg, blackRec3, Color.White);

                            //draw the icecream flavours
                            spriteBatch.Draw(icecreamImg, icecreamRec1, Color.White);
                            spriteBatch.Draw(icecreamImg, icecreamRec2, Color.SaddleBrown);
                            spriteBatch.Draw(icecreamImg, icecreamRec3, Color.Pink);

                            //check if the user is on the second flavour
                            if (flavourNum == 2)
                            {
                                //draw the first scoop onto the container
                                spriteBatch.Draw(scoopImg, scoopRec, ColorIcecream(flavourNum - 1));
                            }
                            break;
                        case SCOOP_STATE:
                            //set background color
                            GraphicsDevice.Clear(Color.Bisque);

                            //call the method to draw the order
                            DrawOrder();

                            //draw the container that the user chose
                            spriteBatch.Draw(containerImg[playerOrder[CONTAINER]], containerRec[playerOrder[CONTAINER]], Color.White);

                            //check if the user is on the second flavour
                            if (flavourNum == 2)
                            {
                                //draw the first scoop on the container
                                spriteBatch.Draw(scoopImg, scoopRec, ColorIcecream(flavourNum - 1));
                            }

                            //draw the icecream with its border
                            spriteBatch.Draw(blackImg, blackRec1, Color.White);
                            spriteBatch.Draw(icecreamImg, icecreamRec1, ColorIcecream(flavourNum));

                            //draw the scooper
                            spriteBatch.Draw(scooperImg, scooperRec, ColorIcecream(flavourNum));
                            break;
                        case SYRUP_STATE:
                            //set the background color
                            GraphicsDevice.Clear(Color.Bisque);

                            //call the method to draw the order
                            DrawOrder();

                            //call the method to draw the icecream
                            DrawIcecream();

                            //draw the three syrup bottles
                            spriteBatch.Draw(bottleImg, bottleRec, Color.SandyBrown);
                            spriteBatch.Draw(bottleImg, bottleRec2, Color.SaddleBrown);
                            spriteBatch.Draw(bottleImg, bottleRec3, Color.HotPink);

                            //draw the syrup flavour icons
                            spriteBatch.Draw(strawberryImg, strawberryRec, Color.White);
                            spriteBatch.Draw(chocolateImg, chocolateRec, Color.White);
                            spriteBatch.Draw(caramelImg, caramelRec, Color.White);
                            break;
                        case TOPPINGS_STATE:
                            //set background color
                            GraphicsDevice.Clear(Color.Bisque);

                            //call the method to draw the order
                            DrawOrder();

                            //call the method to draw the icecream
                            DrawIcecream();

                            //draw the syrup on the icecream
                            spriteBatch.Draw(syrupImg, syrupRec, ColorSyrup());

                            //draw the boxes for the toppings
                            spriteBatch.Draw(neonBoxImg, neonBoxRec1, Color.White);
                            spriteBatch.Draw(neonBoxImg, neonBoxRec2, Color.White);
                            spriteBatch.Draw(neonBoxImg, neonBoxRec3, Color.White);

                            //draw the toppings
                            spriteBatch.Draw(sprinkleBowlImg, sprinkleBowlRec, Color.White);
                            spriteBatch.Draw(chocochipBowlImg, chocochipBowlRec, Color.White);
                            spriteBatch.Draw(cookieImg, cookieRec, Color.White);
                            break;
                    }
                    break;
                case END_GAME:
                    //draw the day money 
                    spriteBatch.DrawString(titleFont, dayMoneyDis, dayMoneyPos, Color.Black);

                    //set the background color
                    GraphicsDevice.Clear(Color.Bisque);

                    //switch statement for the end-game states
                    switch (inEndGameState)
                    {
                        case DNF:
                            //draw the order
                            DrawOrder();

                            //draw the sad face image
                            spriteBatch.Draw(sadImg, sadRec, Color.White);
                            break;
                        case FINISHED:
                            //draw the order
                            DrawOrder();

                            //draw te icecream
                            DrawIcecream();

                            //draw the syrup
                            spriteBatch.Draw(syrupImg, syrupRec, ColorSyrup());

                            //draw the toppings
                            DrawTopping();

                            spriteBatch.Draw(blackImg, blackRec1, Color.White);

                            //draw the second message
                            spriteBatch.DrawString(titleFont, msg2, msg2Pos, Color.Black);

                            //draw the money 
                            spriteBatch.Draw(tenDollarImg, tenDollarRec, Color.White);
                            spriteBatch.Draw(fiveDollarImg, fiveDollarRec, Color.White);
                            spriteBatch.Draw(dollarImg, dollarRec1, Color.White);
                            spriteBatch.Draw(dollarImg, dollarRec2, Color.White);
                            spriteBatch.Draw(dollarImg, dollarRec3, Color.White);
                            spriteBatch.Draw(dollarImg, dollarRec4, Color.White);

                            //draw the money that the player selected text
                            spriteBatch.DrawString(titleFont, playerMoneyDis, playerMoneyPos, Color.Black);
                            break;
                    }
                    break;
            }
            //end the drawing
            spriteBatch.End();
        }

        //Pre: none
        //Post: return the designated color 
        //Desc: tint the buttons based on hover bools
        public Color ButtonColor(bool hover)
        {
            //set the color variable
            Color color;

            //check if hover bool is true
            if (hover)
            {
                //set color to purple
                color = Color.Purple;
            }
            else
            {
                //set color to hot pink
                color = Color.HotPink;
            }

            //return the color variable
            return color;
        }

        //Pre: none
        //Post: return the designated color 
        //Desc: tint the container color based on hover bools
        public Color ContainerColor(bool hover)
        {
            //set color variable
            Color color;

            //check if hover bool is true
            if (hover)
            {
                //set color to pink
                color = Color.Pink;
            }
            else
            {
                //set color to white
                color = Color.White;
            }

            //return the color variable
            return color;
        }

        //Pre: none
        //Post: return the designated color 
        //Desc: color the type of icecream that the player choose 
        public Color ColorIcecream(int flavourNum)
        {
            //set color variable to white
            Color color = Color.White;

            //check if the flavour is vanilla
            if (playerOrder[flavourNum] == VANILLA)
            {
                //set color to white
                color = Color.White;
            }

            //check if the flavour is chocolate
            else if (playerOrder[flavourNum] == CHOCOLATE)
            {
                //set color to brown
                color = Color.SaddleBrown;
            }

            //check if the flavour is strawberry
            else if (playerOrder[flavourNum] == STRAWBERRY)
            {
                //set color to pink
                color = Color.Pink;
            }

            //return the color variable
            return color;
        }

        //Pre: none
        //Post: return the designated color 
        //Desc: color the type of syrup on the icecream that the player choose for the syrup
        public Color ColorSyrup()
        {
            //set color variable to white
            Color color = Color.White;

            //check if the syrup is caramel
            if (playerOrder[SYRUP] == CARAMEL)
            {
                //set color to sandybrown
                color = Color.SandyBrown;
            }

            //check if the syrup is chocolate
            else if (playerOrder[SYRUP] == CHOCOLATE)
            {
                //set color to brown
                color = Color.SaddleBrown;
            }

            //check if the syrup is strawberry
            else if (playerOrder[SYRUP] == STRAWBERRY)
            {
                //set color to pink
                color = Color.HotPink;
            }

            //return the color variable
            return color;
        }

        //Pre: none
        //Post: none
        //Desc: randomly generate order
        public void CreateOrder()
        {
            //randomly generate each type for each component
            order[CONTAINER] = rng.Next(0, 2);
            order[FLAVOUR_ONE] = rng.Next(0, 3);
            order[FLAVOUR_TWO] = rng.Next(0, 3);
            order[SYRUP] = rng.Next(0, 3);
            order[TOPPING] = rng.Next(0, 3);

            //call the name order method to name each component
            NameOrder();
        }

        //Pre: none
        //Post: none
        //Desc: name each component in the order
        public void NameOrder()
        {
            //check if the container is a cup
            if (order[CONTAINER] == CUP)
            {
                //name the container a cup
                orderNames[CONTAINER] = "cup";
            }
            else
            {
                //name the container a cone
                orderNames[CONTAINER] = "cone";
            }

            //check if the syrup is caramel
            if (order[SYRUP] == CARAMEL)
            {
                //set the syrup to caramel
                orderNames[SYRUP] = "caramel";
            }

            //check if the toppings is sprinkles
            if (order[TOPPING] == SPRINKLES)
            {
                //set topping to sprinkles
                orderNames[TOPPING] = "sprinkles";
            }

            //check if the topping is cookies
            else if (order[TOPPING] == COOKIES)
            {
                //set topping to cookies
                orderNames[TOPPING] = "cookies";
            }

            //go through the flavours, syrup and topping components 
            for (int i = 1; i <= 4; i++)
            {
                //check component to see if it is chocolate
                if (order[i] == CHOCOLATE)
                {
                    //set corresponding component to chocolate
                    orderNames[i] = "chocolate";
                }
            }

            //go through the two flavours 
            for (int i = 1; i <= 2; i++)
            {
                //check if the flavour is vanilla
                if (order[i] == VANILLA)
                {
                    //set corrresponding flavour to vanilla
                    orderNames[i] = "vanilla";
                }
            }

            //go through the icecream flavours and syrup
            for (int i = 1; i <= 3; i++)
            {
                //check if component is strawberry
                if (order[i] == STRAWBERRY)
                {
                    //set the component to strawberry
                    orderNames[i] = "strawberry";
                }
            }
        }

        //Pre: none
        //Post: none
        //Desc: draw the order
        public void DrawOrder()
        {
            //draw the character icon
            spriteBatch.Draw(circleImg, circleRec, Color.Pink);
            spriteBatch.Draw(characters[characterNum], characterRec, Color.White);

            //draw the banner and the message 
            spriteBatch.Draw(bannerImg, bannerRec, Color.White);
            spriteBatch.DrawString(titleFont, msg, msgPos, Color.Black);

            //draw the order page and the text
            spriteBatch.Draw(orderImg, orderRec, Color.HotPink);
            spriteBatch.DrawString(orderFont, "Order # " + Convert.ToString(orderNum).PadLeft(4, '0')
                + "\n\n - Container \n            >> " + orderNames[CONTAINER]
                + "\n - Flavour one \n            >> " + orderNames[FLAVOUR_ONE]
                + "\n - Flavour two \n            >> " + orderNames[FLAVOUR_TWO]
                + "\n - Syrup type \n            >> " + orderNames[SYRUP]
                + "\n - Toppings \n            >> " + orderNames[TOPPING], orderPos, Color.Black);
        }

        //Pre: none
        //Post: none
        //Desc: draw the icecream
        public void DrawIcecream()
        {
            //draw the container
            spriteBatch.Draw(containerImg[playerOrder[CONTAINER]], containerRec[playerOrder[CONTAINER]], Color.White);

            //draw the two scoops
            spriteBatch.Draw(scoopImg, scoopRec, ColorIcecream(flavourNum - 1));
            spriteBatch.Draw(scoopImg, scoopRec2, ColorIcecream(flavourNum));
        }

        //Pre: none
        //Post: none
        //Desc: draw the topping on the icecream
        public void DrawTopping()
        {
            //check if the topping is sprinkles
            if (playerOrder[TOPPING] == SPRINKLES)
            {
                //draw the sprinkles
                spriteBatch.Draw(sprinkleImg, sprinkleRec, Color.White);
            }

            //check if the topping is chocolate
            else if (playerOrder[TOPPING] == CHOCOLATE)
            {
                //draw the chocolate chips
                spriteBatch.Draw(chocoToppingImg, chocoToppingRec, Color.White);
            }

            //check if the topping is cookies
            else if (playerOrder[TOPPING] == COOKIES)
            {
                //draw the cookies
                spriteBatch.Draw(cookietoppingImg, cookietoppingRec, Color.White);
            }
        }

        //Pre: none
        //Post: none
        //Desc: re-position the instruction messages
        public void PositionInstructions()
        {
            //re-position the x coordinates of the message postion
            msgPos.X = (((screenWidth + orderRec.Width) / 2) - (titleFont.MeasureString(msg).X) / 2);
            msg2Pos.X = (((screenWidth + orderRec.Width) / 2) - (titleFont.MeasureString(msg2).X) / 2);

            //re-position the banner x coordinate
            bannerRec.X = Convert.ToInt32(msgPos.X) - 90;

            //restate the banner width and height
            bannerRec.Width = Convert.ToInt32(titleFont.MeasureString(msg).X) + 180;
            bannerRec.Height = Convert.ToInt32(titleFont.MeasureString(msg).Y) + 60;
        }

        //Pre: none
        //Post: none
        //Desc: position the title backing
        public void PositionTitleBack()
        {
            //reposition the x and y coordinates for the box
            titleBackRec.X = Convert.ToInt32(dayNumPos.X) - 20;
            titleBackRec.Y = Convert.ToInt32(dayNumPos.Y) - 15;

            //restate the dimensions of the box
            titleBackRec.Width = Convert.ToInt32(sunnyFont.MeasureString(dayNumDis).X) + 40;
            titleBackRec.Height = Convert.ToInt32(sunnyFont.MeasureString(dayNumDis).Y) - 20;
        }

        //Pre: none
        //Post: none
        //Desc: re-set up the game when restarting
        public void SetUpGame()
        {
            //reset the timers
            orderPreTimer = new Timer(5000, false);
            dayTimer = new Timer(5000, false);
            orderTimer = new Timer(60000, false);

            //re-randomize the character
            characterNum = rng.Next(0, 10);

            //add one to the order number and to the day's current orders
            orderNum++;
            dayCurrentOrders++;

            //create a new order
            CreateOrder();

            //set the payments and tips to 0
            payment = 0;
            tips = 0;
            playerMoney = 0;

            //set the flavour number back to 1
            flavourNum = 1;

            //re-position the boxes
            neonBoxRec1 = new Rectangle(screenWidth / 2 - 300, 200, Convert.ToInt32(neonBoxImg.Width / 1.3), Convert.ToInt32(neonBoxImg.Height / 1.3));
            neonBoxRec2 = new Rectangle(screenWidth / 2 + 70, 200, Convert.ToInt32(neonBoxImg.Width / 1.3), Convert.ToInt32(neonBoxImg.Height / 1.3));

            //reposition the container rectangles
            containerRec[CUP] = new Rectangle((neonBoxRec2.X + neonBoxRec2.Width / 2) - (Convert.ToInt32(containerImg[CUP].Width / 1.5) / 2), (neonBoxRec2.Y + neonBoxRec2.Height / 2) - (Convert.ToInt32(containerImg[CUP].Height / 1.5) / 2),
                Convert.ToInt32(containerImg[CUP].Width / 1.5), Convert.ToInt32(containerImg[CUP].Height / 1.5));
            containerRec[CONE] = new Rectangle((neonBoxRec1.X + neonBoxRec1.Width / 2) - (Convert.ToInt32(containerImg[CONE].Width / 1.5) / 2), (neonBoxRec1.Y + neonBoxRec1.Height / 2) - (Convert.ToInt32(containerImg[CONE].Height / 1.5) / 2),
                Convert.ToInt32(containerImg[CONE].Width / 1.5), Convert.ToInt32(containerImg[CONE].Height / 1.5));

            //stop the media player
            MediaPlayer.Stop();
        }

        //Pre: none
        //Post: none
        //Desc: set up the pregame state
        public void SetUpPreGame()
        {
            //set the display text to the day number
            dayNumDis = "DAY " + dayNum;

            //position the text for day number
            dayNumPos = new Vector2((screenWidth / 2) - ((Convert.ToInt32(sunnyFont.MeasureString(dayNumDis).X)) / 2),
                (screenHeight / 2) - (Convert.ToInt32(sunnyFont.MeasureString(dayNumDis).Y) / 2));

            //call the method to position the title back
            PositionTitleBack();

            //stop the media player
            MediaPlayer.Stop();
        }

        //Pre: none
        //Post: none
        //Desc: set up the cone state
        public void SetUpCone()
        {
            //set the new message
            msg = "Pick the container that the customer asked for!";

            //call the method to position the instructions
            PositionInstructions();

            //change the position and dimensions of the order page
            orderRec.X = 5;
            orderRec.Y = 120;
            orderRec.Width = Convert.ToInt32(orderRec.Width / 2.5);
            orderRec.Height = Convert.ToInt32(orderRec.Height / 2.5);

            //change the dimensions of the order text
            orderPos.X = 30;
            orderPos.Y = 140;

            //stop the media player
            MediaPlayer.Stop();
        }

        //Pre: none
        //Post: none
        //Desc: set up the flavour state
        public void SetUpFlavour()
        {
            //set the new message
            msg = "Choose the first icecream flavour!";

            //call the method to re-position the instructions
            PositionInstructions();

            //re-set the cooridinates and dimensions of the container
            containerRec[playerOrder[CONTAINER]].Width = Convert.ToInt32(containerRec[playerOrder[CONTAINER]].Width / 2);
            containerRec[playerOrder[CONTAINER]].Height = Convert.ToInt32(containerRec[playerOrder[CONTAINER]].Height / 2);
            containerRec[playerOrder[CONTAINER]].X = orderRec.Width / 2 - (containerRec[playerOrder[CONTAINER]].Width / 2);
            containerRec[playerOrder[CONTAINER]].Y = 460;

            //position the black rectangles for the icecreams' outlines
            blackRec1 = new Rectangle(orderRec.Width + 100, 200, blackImg.Height, blackImg.Width);
            blackRec3 = new Rectangle(screenWidth - blackRec1.Width - 100, 200, blackImg.Height, blackImg.Width);
            blackRec2 = new Rectangle(((blackRec1.X + blackRec1.Width + blackRec3.X) / 2) - (blackRec1.Width / 2), 200, blackImg.Height, blackImg.Width);
             
            //position the icecream rectangles
            icecreamRec1 = new Rectangle(blackRec1.X + 10, blackRec1.Y + 10, blackRec1.Width - 20, blackRec1.Height - 20);
            icecreamRec2 = new Rectangle(blackRec2.X + 10, blackRec2.Y + 10, blackRec1.Width - 20, blackRec1.Height - 20);
            icecreamRec3 = new Rectangle(blackRec3.X + 10, blackRec3.Y + 10, blackRec1.Width - 20, blackRec1.Height - 20);
        }

        //Pre: none
        //Post: none
        //Desc: set up the scoop state
        public void SetUpScoop()
        {
            //set the new message
            msg = "Click, hold, and scoop the icecream! ";

            //call the method to re-position the instructions
            PositionInstructions();

            //reset the scooper rectangle
            scooperRec = new Rectangle(icecreamRec1.X, 220, scooperImg.Width, scooperImg.Height);

            //set the in-game state to the scooping state
            inGameState = SCOOP_STATE;

            //position the scoop rectangle
            scoopRec = new Rectangle(containerRec[playerOrder[CONTAINER]].Center.X - ((scoopImg.Width / 4) / 2),
                        containerRec[playerOrder[CONTAINER]].Y - scoopImg.Height / 4 + 40,
                        scoopImg.Width / 4, scoopImg.Height / 4);

            //position the icecream and it's outline
            blackRec1 = new Rectangle(orderRec.Width + 120, 200, 600, 200);
            icecreamRec1 = new Rectangle(blackRec1.X + 10, blackRec1.Y + 10, blackRec1.Width - 20, blackRec1.Height - 20);
        }

        //Pre: none
        //Post: none
        //Desc: set up the toppings state
        public void SetUpToppings()
        {
            //set new message
            msg = "Click the topping that the customer ordered!";

            //call the method to re-position the instructions
            PositionInstructions();
            
            //reposition the neon boxes
            neonBoxRec1 = new Rectangle(220, 250, cookieImg.Width/2 , cookieImg.Height/2);
            neonBoxRec2 = new Rectangle(470, 250, cookieImg.Width/2, cookieImg.Height/2);
            neonBoxRec3 = new Rectangle(720, 250, cookieImg.Width/2, cookieImg.Height/2);

            //position the two scoops
            scoopRec = new Rectangle(containerRec[playerOrder[CONTAINER]].Center.X - ((scoopImg.Width / 4) / 2),
                        containerRec[playerOrder[CONTAINER]].Y - scoopImg.Height / 4 + 40,
                        scoopImg.Width / 4, scoopImg.Height / 4);
            scoopRec2 = new Rectangle(containerRec[playerOrder[CONTAINER]].Center.X - ((scoopImg.Width / 4) / 2),
                scoopRec.Y - scoopImg.Height / 4 + 30, scoopImg.Width / 4, scoopImg.Height / 4);

            //position the toppings
            sprinkleBowlRec = new Rectangle(neonBoxRec1.Center.X - (cookieImg.Width / 2 - 20) / 2, 250, 
                cookieImg.Width / 2 - 20, cookieImg.Height / 2 - 20);
            chocochipBowlRec = new Rectangle(neonBoxRec2.Center.X - (cookieImg.Width / 2 - 20) / 2, 250, cookieImg.Width / 2 - 20, cookieImg.Height / 2 - 20);
            cookieRec = new Rectangle(neonBoxRec3.Center.X - (cookieImg.Width / 2 - 20) / 2, 250, cookieImg.Width / 2 - 20, cookieImg.Height / 2 - 20);

            //position the syrup
            syrupRec = new Rectangle(scoopRec2.X, scoopRec2.Y, scoopRec2.Width, syrupImg.Height);
        }

        //Pre: none
        //Post: none
        //Desc: set up the syrup state
        public void SetUpSyrup()
        {
            //set the new message
            msg = "Click the syrup that the customer ordered!";

            //call the method to reposition the instructions
            PositionInstructions();

            //position the second scoop
            scoopRec2 = new Rectangle(containerRec[playerOrder[CONTAINER]].Center.X - ((scoopImg.Width / 4) / 2),
                scoopRec.Y - scoopImg.Height / 4 + 30, scoopImg.Width / 4, scoopImg.Height / 4);
        }

        //Pre: none
        //Post: none
        //Desc: Set up the end state
        public void SetUpEnd()
        {
            //position the toppings on the icecream
            sprinkleRec = new Rectangle(Convert.ToInt32(syrupRec.X), Convert.ToInt32(syrupRec.Y), syrupRec.Width, syrupRec.Height);
            chocoToppingRec = new Rectangle(Convert.ToInt32(syrupRec.X), Convert.ToInt32(syrupRec.Y), syrupRec.Width, syrupRec.Height);
            cookietoppingRec = new Rectangle(Convert.ToInt32(syrupRec.X), Convert.ToInt32(syrupRec.Y), syrupRec.Width - 5, syrupRec.Height - 5);

            //stop the media player
            MediaPlayer.Stop();
        }

        //Pre: none
        //Post: none
        //Desc: set up the finished end state
        public void SetUpFinished()
        {
            //re-set the black rectangle position
            blackRec1 = new Rectangle(orderRec.X + orderRec.Width + 20, 180, screenWidth - orderRec.Width - 100, 350);

            //reposition the ten dollar rectangle
            tenDollarRec.X = blackRec1.X + 20;
            tenDollarRec.Y = blackRec1.Y + 20;

            //reposition the five dollar rectangle
            fiveDollarRec.X = tenDollarRec.X + tenDollarRec.Width + 20;
            fiveDollarRec.Y = blackRec1.Y + 20;

            //reposition all the dollar coin rectangles
            dollarRec1.X = blackRec1.X + 35;
            dollarRec1.Y = tenDollarRec.Y + tenDollarRec.Height + 30;
            dollarRec2.X = dollarRec1.X + dollarRec1.Width + 35;
            dollarRec2.Y = tenDollarRec.Y + tenDollarRec.Height + 30;
            dollarRec3.X = dollarRec2.X + dollarRec1.Width + 35; 
            dollarRec3.Y = tenDollarRec.Y + tenDollarRec.Height + 30;
            dollarRec4.X = dollarRec3.X + dollarRec1.Width + 35; 
            dollarRec4.Y = tenDollarRec.Y + tenDollarRec.Height + 30;
            playerMoneyPos.X = orderRec.Width + 80;
            playerMoneyPos.Y = blackRec1.Y + blackRec1.Height + 20;

            //re-set the message 
            msg2 = "Click the money that the customer owes you, then press Enter";   
        }

        //Pre: none
        //Post: none
        //Desc: check the accuracy for an order
        public void CheckOrder()
        {
            //go through each component of the order
            for (int i = 0; i <= 4; i ++)
            {
                //check if the corresponding components match
                if (playerOrder[i] == order[i])
                {
                    //add one to the payment
                    payment++;
                }
            }
        }

        //Pre: none
        //Post: none
        //Desc: calculate the tip money for an order
        public void CheckTips()
        {
            //set the tips based on the time left on the order timer
            tips = Convert.ToInt32(orderTimer.GetTimeRemaining()) / 10000;
        }

        //Pre: none
        //Post: none
        //Desc: calculate the total money for an order
        public void CheckCustomerMoney()
        {
            //calculate the total money for the order 
            customerMoney = tips + payment;
        }
    }
}
