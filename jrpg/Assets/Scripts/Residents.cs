public sealed partial class Chronicle
{
    static readonly string[] ResidentRoles={"여관 주인","상인","그물 수선공","수문지기","시계탑 관리인"};
    static readonly string[] EarlyRoles={"불씨지기","물물교환상","그물 수선공","물길지기","해시계지기"};

    string ResidentName(int room) {
        if(room<2 || room>6) return "";
        return (TownEra==0?EarlyRoles:ResidentRoles)[room-2];
    }

    // Stable columns follow the buildings, with a separate row for the flooded port.
    static readonly string[,] PortVoices={
        {
            "불 옆에 마른 풀을 깔아 뒀어.\n밤새 바닷바람을 맞진 말고.",
            "조개껍데기 안에 소금을 담았지.\n물을 건너도 흘릴 일이 없거든.",
            "그물에 이름을 새긴 나무패를 달아.\n내 명찰은 물길에 떨어뜨렸나 봐.",
            "오늘 처음 바위 사이로 물을 돌렸어.\n아이들도 발을 딛고 건널 수 있어.",
            "저 돌 그림자가 발끝에 닿을 때쯤\n배들이 모래톱을 지나 돌아올 거야."
        },{
            "방마다 온기 마법을 걸어 뒀어요.\n이불 속에 모래만 털어 주세요.",
            "마나약을 햇빛에 비춰 보세요.\n맑은 건 바닥까지 별빛이 내려앉죠.",
            "그물엔 부양 마법을 걸었는데\n수문에 빠진 제 명찰은 가라앉네요.",
            "수정 한 조각으로 수문을 들어 올려요.\n내릴 땐 여전히 두 손이 필요하죠.",
            "시간 수정에 종소리를 담아 봤소.\n한참 전의 울림도 또렷하더군."
        },{
            "아래층엔 수문 일꾼들이 묵고 있어요.\n다들 밤새 교대로 돌아오더군요.",
            "젖은 갑옷은 꼭 말리고 입어요.\n어제만 해도 버클 셋이 녹슬었답니다.",
            "새 그물을 창고에 들이고 왔더니\n수문 쪽에서 명찰을 잃어버렸어요.",
            "봉인된 명령서가 도착했소.\n창고 쪽은 아직도 불이 꺼져 있는데…",
            "종줄을 새로 꼬아 뒀소.\n한 번만 당겨도 창고까지 울릴 게요."
        },{
            "이 벽에 남은 흠집은 닻줄 자국이에요.\n우릴 구한 배가 지금은 여관이 됐죠.",
            "대피종이 울린 날엔 빈손으로 뛰었죠.\n이젠 이만큼 물건을 들여놓고 살아요.",
            "수문에 그물을 널다 명찰을 흘렸어요.\n그날 절 구한 배의 나무로 만든 건데…",
            "대피종이 울리자 창고 문이 열렸소.\n지금도 그 발소리를 잊을 수가 없지.",
            "종루에서 보면 배 모양 지붕이 보여요.\n스무 해 전엔 그게 진짜 배였죠."
        },{
            "위층 침대는 뱃전에 묶어 놨어요.\n물이 들면 방째로 떠오른답니다.",
            "마른 천 한 장도 귀한 때죠.\n약병 마개는 두 번씩 확인해 두세요.",
            "물에 뜨는 집들을 그물로 이어요.\n수문 쪽 매듭을 매다 명찰을 잃었죠.",
            "옛 수위 눈금은 벌써 바다 밑이오.\n지금은 지붕 위에 새로 새기고 있지.",
            "바닷물이 매일 한 계단씩 올라와요.\n아직은 태엽까지 닿지 않았어요."
        },{
            "이층에 마른 자리가 조금 남았어요.\n젖은 장화는 계단에 벗어 두세요.",
            "물에 잠긴 선반에서 겨우 건져 냈죠.\n약병 안은 멀쩡하니 안심하세요.",
            "수문 옆에서 그물을 건지다\n나무 명찰을 놓쳤어요. 제 이름인데…",
            "짧게 세 번, 길게 두 번.\n옛 창고에서 쓰던 구조 신호요.",
            "시침은 스무 해 전에 멎었소.\n그런데 밤마다 아래에서 종이 울려."
        }
    };

    string ResidentLine(int room) {
        if(room<2 || room>6) return "";
        if(room==4) {
            if(errand==1) return "수문 쪽에서 마지막으로 봤어요.\n나무 명찰에 파란 실이 달려 있어요.";
            if(errand==2) return "그 파란 실… 제 명찰이 맞아요!\n이름이 지워지지 않아서 다행이에요.";
            if(errand==3) return "이번엔 명찰을 두 겹으로 꿰맸어요.\n이제 파도도 못 풀겠죠?";
        }
        if(room==5 && errand==1) return "파란 실이 매달린 나무패 말이오?\n이 수문 근처를 잘 살펴보시오.";
        return PortVoices[RuinedPort?5:TownEra,room-2];
    }

    static readonly string[] CoatDark={"#844138","#393066","#1D535F","#31445E","#4B344A"};
    static readonly string[] CoatLight={"#DA7850","#8C76CE","#4FB5A6","#7B9BBB","#B07054"};
    static readonly string[] HairTones={"#AA513B","#453053","#905536","#313049","#B8CBD4"};

    void DrawResident(int room,float x,float y) {
        if(room<2 || room>6) return;
        const string ink="#19182D", skin="#E9A573", cream="#FFE0AA", gold="#F2B44C", white="#FFFADE";
        int i=room-2;
        string coat=CoatDark[i], trim=CoatLight[i], hair=HairTones[i];
        int bob=Sin(time*3+i)>.35f?1:0;
        void P(int u,int v,int w,int h,string color) {
            c.Rect(x+(u-10)*3,y+(v-32+(v<23?bob:0))*3,w*3,h*3,color);
        }
        c.Shadow(x,y,29,10);
        c.BeginActor(x,y);
        for(int k=4;k<14;k+=7) {
            P(k,25,5,7,ink); P(k+1,27,3,3,coat); P(k+1,30,3,1,"#86563A");
        }
        P(4,15,12,13,ink); P(2,17,16,8,ink); P(3,18,14,6,trim);
        P(5,16,10,11,coat); P(6,17,4,8,trim); P(6,16,8,2,cream);
        P(5,23,10,2,ink); P(9,23,3,2,gold); P(9,23,1,1,white);
        P(3,22,2,2,skin); P(15,22,2,2,skin);
        P(4,3,12,13,ink); P(2,6,16,8,ink); P(3,6,14,7,hair);
        P(5,4,10,5,hair); P(5,9,10,6,skin); P(6,9,8,5,cream);
        P(5,8,3,2,hair); P(13,8,2,3,hair); P(6,5,5,1,cream);
        bool blink=Sin(time*1.7f+i)>.992f;
        P(7,11,1,blink?1:2,ink); P(12,11,1,blink?1:2,ink);
        P(9,14,2,1,"#A25247");
        if(room==2) {
            P(6,1,8,4,ink); P(7,2,6,3,hair); P(6,4,8,1,gold);
            P(4,7,12,1,white); P(7,19,6,5,cream); P(6,24,8,3,white);
        } else if(room==3) {
            P(3,3,14,5,ink); P(4,4,12,3,trim); P(1,7,18,2,ink);
            P(2,7,16,1,gold); P(14,5,2,3,white); P(10,18,1,5,gold);
        } else if(room==4) {
            P(3,5,14,2,trim); P(15,6,3,3,coat); P(17,8,2,5,trim);
            P(5,16,10,2,trim); P(12,18,2,5,trim); P(13,19,1,2,white);
        } else if(room==5) {
            P(5,2,10,5,ink); P(4,4,12,4,trim); P(3,7,14,2,ink);
            P(9,3,2,5,gold); P(4,7,12,1,gold);
            P(1,16,6,4,ink); P(2,17,4,2,trim); P(2,17,4,1,white);
            P(17,7,2,24,ink); P(17,9,1,21,gold); P(16,6,4,4,gold);
        } else {
            P(5,13,2,3,hair); P(13,13,2,3,hair); P(7,15,6,3,hair);
            P(9,17,3,2,white); P(5,10,4,1,ink); P(11,10,4,1,ink);
            P(6,13,3,1,gold); P(11,13,3,1,gold);
            P(13,19,4,4,gold); P(14,20,2,2,white); P(14,20,1,1,ink);
        }
        c.EndActor();
    }
}
