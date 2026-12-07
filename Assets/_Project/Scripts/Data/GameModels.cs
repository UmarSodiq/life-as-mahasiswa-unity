using System;
using System.Collections.Generic;

namespace LifeAsMahasiswa.Data
{
    [Serializable]
    public class KosOption
    {
        public KosId id;
        public string name;
        public KosTier tier;
        public string tierLabel;
        public string area;
        public int rent;
        public float distanceKm;
        public int walkMinutes;
        public int walkEnergyCost;
        public int ojolFare;
        public int motorMinutes;
        public int motorFuelCost;
        public FurnitureId[] includedFurniture;
        public string description;
        public string highlight;
    }

    [Serializable]
    public class FurnitureSpec
    {
        public FurnitureId id;
        public string name;
        public int price;
        public float width;
        public float depth;
        public float height;
        public string category;
        public string shortEffect;
        public string description;
    }

    [Serializable]
    public class PlacedFurniture
    {
        public string uid;
        public FurnitureId itemId;
        public float x;
        public float z;
        public float rotY;
    }

    [Serializable]
    public class DeliveryBox
    {
        public string uid;
        public FurnitureId itemId;
        public float x;
        public float z;
    }

    [Serializable]
    public class MenuItemDef
    {
        public string id;
        public string name;
        public int price;
        public int hunger;
        public int energy;
        public int mood;
        public string desc;
    }

    [Serializable]
    public class WarungItemDef
    {
        public string id;
        public string name;
        public int price;
        public WarungItemKind kind;
        public bool hasConsumable;
        public ConsumableId consumableId;
        public string desc;
    }

    [Serializable]
    public class CourseDef
    {
        public string id;
        public string code;
        public string name;
        public int sks;
        public int dayOfWeek; // 1 = Senin .. 5 = Jumat
        public int startHour; // 8 or 13
        public int endHour;   // 10 or 15
        public string roomLabel;
    }

    [Serializable]
    public class CourseProgress
    {
        public string courseId;
        public int attended;
        public int missed;
        public int quizTotal;
        public int quizCount;
        public int assignmentScoreSum;
        public int assignmentCount;
        public bool hasUtsScore;
        public int utsScore;
        public bool hasUasScore;
        public int uasScore;
    }

    [Serializable]
    public class Assignment
    {
        public string id;
        public string courseId;
        public string courseName;
        public string title;
        public int dueDay;
        public int progress;
        public int qualityBonus;
        public bool completed;
        public bool needsPrint;
        public bool printed;
    }

    [Serializable]
    public class QuizQuestion
    {
        public string q;
        public string[] options;
        public int correctIndex;
    }

    [Serializable]
    public class OrgSpec
    {
        public OrgId id;
        public string name;
        public string shortName;
        public string desc;
        public string perk;
    }

    [Serializable]
    public class ScholarshipSpec
    {
        public ScholarshipId id;
        public string name;
        public int amount;
        public float minGpa;
        public int minOrgPoints;
        public string desc;
    }

    [Serializable]
    public class Transaction
    {
        public string id;
        public int semester;
        public int day;
        public string time;
        public TxCategory category;
        public string label;
        public int amount;
        public PaymentMethod method;
    }

    [Serializable]
    public class ChatMessage
    {
        public string id;
        public string sender;
        public string role;
        public int semester;
        public int day;
        public string time;
        public string text;
        public bool read;
    }

    [Serializable]
    public class InteractableMeta
    {
        public InteractKind kind;
        public string label;
        public string subLabel;
        public string uid;
        public FurnitureId furnitureId;
    }

    [Serializable]
    public class InventoryEntry
    {
        public ConsumableId id;
        public int count;
    }

    [Serializable]
    public class GameState
    {
        public int version = 1;
        public string playerName = "Bima";
        public Honorific honorific = Honorific.Mas;
        public MajorId major = MajorId.Informatika;
        public KosId kosId = KosId.KosMerapi;

        public int semester = 1;
        public int day = 1;
        public float minuteOfDay = 390f;
        public WeatherType weather = WeatherType.Cerah;
        public SceneId scene = SceneId.Neighborhood;

        public int cash;
        public int bank;
        public float energy = 95f;
        public float hunger = 82f;
        public float mood = 85f;
        public float electricity = 85f;
        public bool roomLightOn = true;
        public bool kosDoorOpen = false;

        public bool ownsMotor = false;
        public float motorFuel = 100f;

        public bool rentPaidThisMonth = true;
        public int unpaidMonths = 0;
        public bool emergencyParentUsedThisSem = false;
        public bool lateFineAppliedThisMonth = false;

        public List<PlacedFurniture> placedFurniture = new List<PlacedFurniture>();
        public List<DeliveryBox> deliveryBoxes = new List<DeliveryBox>();
        public int galonServings = 0;
        public List<InventoryEntry> inventory = new List<InventoryEntry>();

        public List<string> attendedClassSlotsToday = new List<string>();
        public List<CourseProgress> courseProgress = new List<CourseProgress>();
        public List<Assignment> assignments = new List<Assignment>();

        public OrgId joinedOrg = OrgId.None;
        public int orgPoints = 0;
        public bool orgActivityDoneToday = false;
        public List<ScholarshipId> claimedScholarships = new List<ScholarshipId>();

        public int partTimeCountTotal = 0;
        public bool partTimeDoneToday = false;
        public List<Transaction> transactions = new List<Transaction>();
        public List<ChatMessage> messages = new List<ChatMessage>();

        public string lastNightSleepNote = "";
        public bool pendingSemesterReport = false;
        public string gameOverReason = "";
        public bool sfxEnabled = true;

        public int GetInventory(ConsumableId id)
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i].id == id) return inventory[i].count;
            }
            return 0;
        }

        public void SetInventory(ConsumableId id, int count)
        {
            int clamped = count < 0 ? 0 : count;
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i].id == id)
                {
                    inventory[i].count = clamped;
                    return;
                }
            }
            inventory.Add(new InventoryEntry { id = id, count = clamped });
        }

        public void AddInventory(ConsumableId id, int delta)
        {
            SetInventory(id, GetInventory(id) + delta);
        }

        public CourseProgress GetCourseProgress(string courseId)
        {
            for (int i = 0; i < courseProgress.Count; i++)
            {
                if (courseProgress[i].courseId == courseId) return courseProgress[i];
            }
            return null;
        }

        public bool HasAttendedSlot(string slotKey)
        {
            return attendedClassSlotsToday.Contains(slotKey);
        }

        public void MarkAttendedSlot(string slotKey)
        {
            if (!attendedClassSlotsToday.Contains(slotKey))
            {
                attendedClassSlotsToday.Add(slotKey);
            }
        }

        public bool HasClaimedScholarship(ScholarshipId id)
        {
            return claimedScholarships.Contains(id);
        }
    }
}
